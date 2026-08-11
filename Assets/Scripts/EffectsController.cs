using UnityEngine;
using EZObjectPools;

namespace Games.JumpingJoe
{
    public class EffectsController : MonoBehaviour
    {
        public static EffectsController i;

        public GameObject nearMissSparklePrefab;

        private EZObjectPool nearMissSparklePool;

        void Awake()
        {
            i = this;
            nearMissSparklePool =
                EZObjectPool.CreateObjectPool(nearMissSparklePrefab, "NearMissSparkle", 3, true, true, false);
        }

        public void nearMissSparkle(Vector3 position)
        {
            nearMissSparklePool.TryGetNextObject(position + Vector3.up, Quaternion.identity);
        }
    }
}