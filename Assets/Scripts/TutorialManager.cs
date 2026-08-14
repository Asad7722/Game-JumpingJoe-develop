using System;
using System.Collections;
using System.Collections.Generic;
using Games.JumpingJoe;
using UnityEngine;
using UnityEngine.UI;

public class TutorialManager : MonoBehaviour
{
    public int currentStepIndex;
    public TutorialStep[] steps;
    private Transform parent;
    public Image tutorialAvatar;
    private bool _show;
    private Dictionary<string, TutorialStep> tutorialSteps;
    public static TutorialManager i;
    private TutorialStep currentTutorialStep;
    private Action hiddenAction;
    private int currentTutorialIndex = 0;
    public CanvasGroup uiCanvasGroup;
    public static bool isTutorialShown;

    [Tooltip("Off suppresses gameplay tutorial steps. The control-scheme demos listed in " +
             "ControlHintIds are exempt and always play, so players still see how their " +
             "chosen input mode works.")]
    public bool gameplayTutorialsEnabled;

    private static readonly HashSet<string> ControlHintIds = new()
    {
        "tap_tutorial",
        "joystick_tutorial",
        "swipe_tutorial"
    };

    void Awake()
    {
        if (!i)
        {
            i = this;
            PrepareTutorialStepDictionary();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private bool isLooping;
    private Coroutine tutorialLoopCoroutine;

    public void ShowTutorialLoop(string tutorialId)
    {
        if (!gameplayTutorialsEnabled && !ControlHintIds.Contains(tutorialId)) return;
        if (!tutorialSteps.ContainsKey(tutorialId)) return;
        if (isLooping) return;
        isLooping = true;
        tutorialLoopCoroutine = StartCoroutine(ShowTutorialStepsRepeatedly(tutorialId));
    }

    private IEnumerator ShowTutorialStepsRepeatedly(string tutorialId)
    {
        currentTutorialStep = tutorialSteps[tutorialId];
        while (isLooping)
        {
            for (int i = 0; i < currentTutorialStep.tutorialElementToShow.Length; i++)
            {
                GameObject element = currentTutorialStep.tutorialElementToShow[i];
                if (element != null)
                {
                    element.SetActive(true);
                }

                yield return new WaitForSeconds(2f);
                if (element != null)
                {
                    element.SetActive(false);
                }
            }
        }
    }

    public void StopTutorialLoop()
    {
        isLooping = false;
        if (tutorialLoopCoroutine != null)
        {
            StopCoroutine(tutorialLoopCoroutine);
            tutorialLoopCoroutine = null;
        }

        HideTutorial();
    }

    public void HideTutorial()
    {
        _show = false;
        if (currentTutorialStep != null)
        {
            foreach (GameObject element in currentTutorialStep.tutorialElementToShow)
            {
                if (element != null)
                    element.SetActive(false);
            }
        }

        if (uiCanvasGroup != null)
        {
            uiCanvasGroup.interactable = true;
            uiCanvasGroup.blocksRaycasts = true;
        }
    }

    void PrepareTutorialStepDictionary()
    {
        tutorialSteps = new Dictionary<string, TutorialStep>();
        foreach (TutorialStep step in steps)
        {
            if (!tutorialSteps.ContainsKey(step.tutorialId))
            {
                tutorialSteps.Add(step.tutorialId, step);
            }
        }
    }

    public void TryShowTutorialStep(string tutorialStep, float delay = 0)
    {
        if (tutorialSteps.ContainsKey(tutorialStep))
        {
            ShowTutorialLoop(tutorialStep);
            isTutorialShown = true;
        }
    }

    private void ShowNextTutorialElement()
    {
        if (currentTutorialStep != null)
        {
            foreach (GameObject element in currentTutorialStep.tutorialElementToShow)
            {
                if (element != null)
                    element.SetActive(false);
            }
        }

        uiCanvasGroup.interactable = false;
        uiCanvasGroup.blocksRaycasts = false;
        if (currentStepIndex < currentTutorialStep.tutorialElementToShow.Length)
        {
            GameObject element = currentTutorialStep.tutorialElementToShow[currentStepIndex];
            if (element != null)
            {
                element.SetActive(true);
            }

            currentStepIndex++;
        }
        else
        {
            _show = false;
            JsonPrefs.SetInt("tutorial", 1);
            uiCanvasGroup.interactable = true;
            uiCanvasGroup.blocksRaycasts = true;
        }
    }

    public void ShowNextTutorialManually()
    {
        if (!_show || currentTutorialStep == null) return;
        StopAllCoroutines();
        ShowNextTutorialElement();
    }

    public void HideActiveTutorial()
    {
        if (_show && currentTutorialStep != null)
        {
            _show = false;
            currentTutorialStep.isActive = false;
            foreach (GameObject element in currentTutorialStep.tutorialElementToShow)
            {
                element.SetActive(false);
            }
        }
    }

    public bool DoesTutorialElementContain(String searchString)
    {
        if (currentTutorialStep != null)
        {
            foreach (GameObject element in currentTutorialStep.tutorialElementToShow)
            {
                if (element != null && element.activeSelf)
                {
                    if (element.name.Contains(searchString))
                    {
                        return true;
                    }
                }
            }
        }

        return false;
    }
}

[Serializable]
public class TutorialStep
{
    public string tutorialId;
    public GameObject[] tutorialElementToShow;

    public bool isActive
    {
        get { return PlayerPrefsX.GetBool(tutorialId, true); }
        set { PlayerPrefsX.SetBool(tutorialId, value); }
    }
}