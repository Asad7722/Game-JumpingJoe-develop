using UnityEngine;

namespace Games.JumpingJoe
{
    public class LavaColumn : MonoBehaviour
    {
        void Start()
        {
            float randomValue = AutoRandom.Range(0f, 2f);

            GetComponent<Animation>()["lava_column"].time = randomValue;
        }
    }
}