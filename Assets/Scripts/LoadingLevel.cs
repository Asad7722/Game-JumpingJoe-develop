using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Games.JumpingJoe
{
    public class LoadingLevel : MonoBehaviour
    {
        public Image progressBar;
        public Animator animator;

        void Update()
        {
            if (Input.anyKeyDown)
            {
                animator.speed = 3f;
            }
        }

        public void playSound()
        {
            GetComponent<AudioSource>().Play();
        }

        public void loadGame()
        {
            StartCoroutine(loadScene("GameScene_JumpingJoe"));
        }

        IEnumerator loadScene(string name)
        {
            AsyncOperation async = SceneManager.LoadSceneAsync(name);
            while (!async.isDone)
            {
                progressBar.fillAmount = async.progress;
                yield return null;
            }
        }

        void OnApplicationPause(bool isPaused)
        {
        }
    }
}