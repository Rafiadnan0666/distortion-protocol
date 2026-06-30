using UnityEngine;

namespace DistortionProtocol
{
    public class InputHandler : MonoBehaviour
    {
        public static InputHandler Instance { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public Vector2 GetMoveInput()
        {
            return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        }

        public bool GetInteractInput()
        {
            return Input.GetKeyDown(KeyCode.Space);
        }

        public bool GetConfirmInput()
        {
            return Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return);
        }

        public bool GetCancelInput()
        {
            return Input.GetKeyDown(KeyCode.Escape);
        }

        public bool GetPauseInput()
        {
            return Input.GetKeyDown(KeyCode.Escape);
        }

        public bool GetAnyKey()
        {
            return Input.anyKeyDown;
        }

        public Vector2 GetNavigateInput()
        {
            float vert = 0f;
            if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) vert = 1f;
            else if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S)) vert = -1f;
            return new Vector2(0f, vert);
        }
    }
}
