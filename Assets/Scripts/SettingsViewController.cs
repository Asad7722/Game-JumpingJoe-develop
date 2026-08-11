using System;
using GO4.SDK;
using UnityEngine;
using Zenject;

namespace Games.JumpingJoe
{
    public class SettingsViewController : Popup
    {
        [Inject] private GO4SDK _sdk;

        public GameMenuController menuController;
        public SelectControlMethod selectControlMethod;
        private Animator animator;
        private Action actionAfterHide;
        private Popup currentPopup;
        public GameObject popupShadow;
        public RectTransform controlMethodContainer;
        public RectTransform musictogglesContainer;

        void Start()
        {
            animator = GetComponent<Animator>();
        }

        public void show()
        {
            registerPopup();

            if (_sdk.IsArcade)
            {
                controlMethodContainer.gameObject.SetActive(false);
                musictogglesContainer.anchoredPosition = new Vector2(musictogglesContainer.anchoredPosition.x, 0);
            }

            actionAfterHide = null;
            AudioManager.i.PlayOneShot("woosh");
            animator.SetBool("show", true);
            popupShadow.gameObject.SetActive(true);
        }

        private void showSettingsViewHandler()
        {
            currentPopup.hidden -= showSettingsViewHandler;
            show();
        }

        public void hideWithAction(Action action)
        {
            actionAfterHide = action;
            hide();
        }

        public override void onBackButtonHandler()
        {
            hide();
        }

        public override void hide()
        {
            AudioManager.i.PlaySound("click");
            unregisterPopup();
            animator.SetBool("show", false);
        }

        public override void onHideHandler()
        {
            if (actionAfterHide != null)
            {
                actionAfterHide();
            }
            else
            {
                if (hidden != null)
                {
                    hidden();
                }
            }

            popupShadow.SetActive(false);
        }

        public void onSelectControlMethodClick()
        {
            AudioManager.i.PlaySound("click");
            hideWithAction(showSelectControlMethod);
            currentPopup = selectControlMethod;
            currentPopup.hidden += showSettingsViewHandler;
        }

        private void showSelectControlMethod()
        {
            selectControlMethod.gameObject.SetActive(true);
            selectControlMethod.GetComponent<SelectControlMethod>().showCaption(false);
        }
    }
}