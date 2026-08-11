using System.Collections;
using UnityEngine;

namespace Games.JumpingJoe
{
    public interface Explodable
    {
        void explode();
    }

    public class Spikes : MonoBehaviour, Explodable
    {
        public GameObject spriteGameObject;
        public GameObject particlesGameObject;
        public ParticleSystem destroyParticleSystem;

        [System.Obsolete]
        public virtual void explode()
        {
            destroyParticleSystem.startColor = GameController.i.getCurrentPalette().foreground;
            spriteGameObject.SetActive(false);
            particlesGameObject.SetActive(true);
            StartCoroutine(waitAndDestroy());
        }

        private IEnumerator waitAndDestroy()
        {
            yield return new WaitForSeconds(1.5f);
            Destroy(gameObject);
        }
    }
}