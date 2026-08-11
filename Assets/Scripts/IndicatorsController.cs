using UnityEngine;
using System.Collections.Generic;

namespace Games.JumpingJoe
{
    public class IndicatorsController : MonoBehaviour
    {
        public static float START_BLINK_ANIMATION_TIME = 3;

        public GameObject cloudIndicator;
        public GameObject diamondIndicator;
        public GameObject magnetIndicator;

        public Dictionary<IndicatorType, Status> indicators = new();

        public enum IndicatorType
        {
            Zoom,
            Magnet,
            GoldRush
        }

        public enum Status
        {
            Show,
            Hide,
            Blink
        }

        void Start()
        {
            HideIndicator(IndicatorType.Zoom);
            HideIndicator(IndicatorType.Magnet);
            HideIndicator(IndicatorType.GoldRush);
        }

        public void ShowIndicator(IndicatorType type)
        {
            GameObject currentIndicator = FindCurrentIndicator(type);
            currentIndicator.SetActive(true);
            currentIndicator.GetComponent<Animator>().SetBool("hide", false);

            if (indicators.ContainsKey(type) == false)
            {
                indicators.Add(type, Status.Show);
            }
            else
            {
                indicators[type] = Status.Show;
            }
        }

        public void StartHideAnimation(IndicatorType type)
        {
            if (indicators[type] == Status.Blink)
                return;

            GameObject currentIndicator = FindCurrentIndicator(type);
            currentIndicator.SetActive(true);
            currentIndicator.GetComponent<Animator>().SetBool("hide", true);

            indicators[type] = Status.Blink;
        }

        public void HideIndicator(IndicatorType type)
        {
            GameObject currentIndicator = FindCurrentIndicator(type);

            currentIndicator.SetActive(false);

            if (indicators.ContainsKey(type) == false)
            {
                indicators.Add(type, Status.Hide);
            }
            else
            {
                indicators[type] = Status.Hide;
            }
        }

        public GameObject FindCurrentIndicator(IndicatorType type)
        {
            GameObject currentIndicator = null;

            switch (type)
            {
                case IndicatorType.GoldRush:
                    currentIndicator = diamondIndicator;
                    break;
                case IndicatorType.Magnet:
                    currentIndicator = magnetIndicator;
                    break;
                case IndicatorType.Zoom:
                    currentIndicator = cloudIndicator;
                    break;
                default:
                    break;
            }

            return currentIndicator;
        }
    }
}