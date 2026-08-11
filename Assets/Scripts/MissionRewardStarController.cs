using System.Collections;
using UnityEngine;

namespace Games.JumpingJoe
{
    public class MissionRewardStarController : MonoBehaviour
    {
        public delegate void RewardStarDelegate(MissionRewardStarController starController);

        public RewardStarDelegate centered;
        public RewardStarDelegate finished;

        private Animator _animator;
        private float _delay;

        public float moveToDestinationPointTime;
        public float moveToCenterPointTime;

        private Transform _centerPositionTransform;
        private Transform _destinationPointTransform;

        public AudioSource startAudio;
        public AudioSource centerAudio;

        void Awake()
        {
            _animator = GetComponent<Animator>();
        }

        public void startAnimation(Transform animationParent, Transform centerPositionTransform,
            Transform destinationPositionTransform, float delay)
        {
            _centerPositionTransform = centerPositionTransform;
            _destinationPointTransform = destinationPositionTransform;
            _delay = delay;

            transform.SetParent(animationParent);

            StartCoroutine("IStartAnimation", _delay);
        }

        IEnumerator IStartAnimation(float delay)
        {
            yield return new WaitForSeconds(delay);
            AudioManager.i.PlayOneShot("mission_claim_start");
            _animator.SetTrigger("go_to_center");
            iTween.MoveTo(gameObject,
                iTween.Hash("position", _centerPositionTransform.position, "time", moveToCenterPointTime, "easeType",
                    "easeInOutQuad", "onComplete", "moveToCenterPointCompleteHandler"));
        }

        public void moveToCenterPointCompleteHandler()
        {
            StartCoroutine("startMoveToDestinationPointAnimation");
        }

        private IEnumerator startMoveToDestinationPointAnimation()
        {
            _animator.SetTrigger("fire");

            yield return new WaitForSeconds(0.5f);

            AudioManager.i.PlayOneShot("mission_claim_center");

            if (centered != null)
            {
                centered(this);
            }

            iTween.MoveTo(gameObject,
                iTween.Hash("position", _destinationPointTransform.position, "time", moveToDestinationPointTime,
                    "easeType", "easeInBack", "delay", 0, "onComplete", "moveToDestinationPointCompleteHandler"));
        }

        public void moveToDestinationPointCompleteHandler()
        {
            if (finished != null)
            {
                finished(this);
            }

            AudioManager.i.PlayOneShot("mission_claim_end");
            Destroy(gameObject);
        }
    }
}