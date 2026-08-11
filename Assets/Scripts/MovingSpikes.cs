using UnityEngine;

namespace Games.JumpingJoe
{
    public class MovingSpikes : Spikes
    {
        private GameController gameController;
        private Animation anim;
        private int lineNumber;
        private bool isHidden;

        void Start()
        {
            anim = GetComponent<Animation>();
            gameController = GameObject.Find("GameController").GetComponent<GameController>();
        }

        void Update()
        {
            if (gameController.getCurrentLine() == lineNumber - 1 && !isHidden)
            {
                isHidden = true;
                anim.Play("moving_spikes_hide");
            }
        }

        public void onHidden()
        {
            Destroy(gameObject);
        }

        public void setLineNumber(int lineNumber)
        {
            this.lineNumber = lineNumber;
        }

        [System.Obsolete]
        public override void explode()
        {
            isHidden = true;
            base.explode();
        }
    }
}