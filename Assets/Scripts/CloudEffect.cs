using System.Collections;
using UnityEngine;

namespace Games.JumpingJoe
{
    public class CloudEffect : MonoBehaviour
    {
        public Animation anim;
        public GameObject container;

        public void show()
        {
            container.SetActive(true);
            anim.Play();
        }

        public void hide()
        {
            anim.Play("cloud-away");
            StartCoroutine(hideCoroutine());
        }

        public IEnumerator hideCoroutine()
        {
            yield return new WaitForSeconds(0.5f);
            container.SetActive(false);
        }
    }
}