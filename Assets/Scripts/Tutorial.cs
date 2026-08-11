using DG.Tweening;
using GO4.SDK;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Games.JumpingJoe
{
    public class Tutorial : MonoBehaviour
    {
        [Inject] private GO4SDK _sdk;

        public GameObject[] images;
        public GameObject kioskTutorial, normalTutorial;
        public int count, Final_Count;
        float Anim_Time = 0.4f;
        public GameObject doneBtn;
        public GameObject nextBtn;
        public Transform Dots_Parent;
        [SerializeField] Sprite on, off;

        private void OnEnable()
        {
            doneBtn.SetActive(false);
            Atstart();
            count = 0;
            images[count].SetActive(true);
            doneBtn.SetActive(false);
            nextBtn.SetActive(true);
            images[count].transform.DOLocalMoveX(0f, Anim_Time).SetEase(Ease.Linear);
            Dots_parent_ENDIs(count);
        }

        private void OnDisable()
        {
            images[count].SetActive(false);
        }

        void Atstart()
        {
            for (int i = 1; i < images.Length; i++)
            {
                images[i].gameObject.SetActive(false);
                images[i].transform.DOLocalMoveX(1100f, 0f);
            }
        }

        public void onNext()
        {
            int a = count;
            count++;
            if (count == 1)
            {
                if (_sdk.IsArcade)
                {
                    images[count] = kioskTutorial;
                }
                else
                {
                    images[count] = normalTutorial;
                }
            }

            images[a].transform.DOLocalMoveX(-1100f, Anim_Time).SetEase(Ease.Linear).OnComplete(() =>
            {
                images[a].transform.DOLocalMoveX(0f, 0f);
                images[a].SetActive(false);
            });
            images[count].SetActive(true);
            images[count].transform.DOLocalMoveX(1100f, 0f);
            images[count].transform.DOLocalMoveX(0f, Anim_Time).SetEase(Ease.Linear);
            Dots_parent_ENDIs(count);
            if (count == Final_Count)
            {
                doneBtn.SetActive(true);
                nextBtn.SetActive(false);
            }
            else
            {
            }
        }

        void Dots_parent_ENDIs(int indx)
        {
            for (int i = 0; i < Dots_Parent.childCount; i++)
            {
                Dots_Parent.GetChild(i).GetComponent<Image>().sprite = off;
            }

            Dots_Parent.GetChild(indx).GetComponent<Image>().sprite = on;
        }
    }
}