using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Games.JumpingJoe
{
    public class RandomImageSelector : MonoBehaviour
    {
        public Sprite[] spriteArray;
        public Image[] imageComponent;
        public float changeInterval = 1f;

        private void OnEnable()
        {
            if (spriteArray.Length == 0)
            {
                return;
            }

            StartCoroutine(ChangeSpriteRoutine());
        }

        private IEnumerator ChangeSpriteRoutine()
        {
            while (true)
            {
                int randomIndex = AutoRandom.Range(0, spriteArray.Length);
                Sprite randomSprite = spriteArray[randomIndex];
                foreach (Image image in imageComponent)
                {
                    if (image != null)
                    {
                        image.sprite = randomSprite;
                    }
                }

                yield return new WaitForSeconds(changeInterval);
            }
        }
    }
}