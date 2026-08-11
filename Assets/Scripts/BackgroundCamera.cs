using UnityEngine;

namespace Games.JumpingJoe
{
    public class BackgroundCamera : MonoBehaviour
    {
        GameController game;
        Camera backgroundCamera;

        void Start()
        {
            game = GameObject.Find("GameController").GetComponent<GameController>();
            backgroundCamera = GetComponent<Camera>();
        }

        void Update()
        {
            transform.position =
                new Vector3(transform.position.x, Camera.main.transform.position.y, transform.position.z);
            backgroundCamera.backgroundColor = game.getCurrentPalette().background;
        }
    }
}