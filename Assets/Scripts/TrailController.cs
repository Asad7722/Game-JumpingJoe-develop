using UnityEngine;

namespace Games.JumpingJoe
{
    public class TrailController : MonoBehaviour
    {
        private ParticleSystem particles;

        private bool isOriginalLooping;

        void Start()
        {
            particles = GetComponent<ParticleSystem>();
        }

        public void onJump()
        {
            if (particles)
            {
                particles.Play();
            }
        }

        [System.Obsolete]
        public void startEmiting()
        {
            if (particles)
            {
                isOriginalLooping = particles.loop;
                particles.loop = true;
                particles.Play();
            }
        }

        [System.Obsolete]
        public void endEmiting()
        {
            if (particles && !isOriginalLooping)
            {
                particles.loop = false;
                particles.Stop();
            }
        }
    }
}