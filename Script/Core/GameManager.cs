using UnityEngine;
using UnityEngine.SceneManagement;

namespace DistortionProtocol
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [SerializeField] private GameState currentState = GameState.Exploration;
        [SerializeField] private int playerScore;
        [SerializeField] private int highScore;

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

        private void Start()
        {
            EventBus.RaiseGameStateChanged(currentState);
            highScore = PlayerPrefs.GetInt("HighScore", 0);
        }

        public void SetState(GameState newState)
        {
            if (currentState == newState) return;
            currentState = newState;
            EventBus.RaiseGameStateChanged(currentState);
            Time.timeScale = currentState == GameState.Paused ? 0f : 1f;
        }

        public GameState GetState() => currentState;

        public bool IsState(GameState state) => currentState == state;

        public void AddScore(int points)
        {
            playerScore += points;
            if (playerScore > highScore)
            {
                highScore = playerScore;
                PlayerPrefs.SetInt("HighScore", highScore);
                PlayerPrefs.Save();
            }
            EventBus.RaiseScoreChanged(playerScore, highScore);
        }

        public int GetScore() => playerScore;
        public int GetHighScore() => highScore;

        public void RestartGame()
        {
            Time.timeScale = 1f;
            CleanupPersistentManagers();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void LoadMainMenu()
        {
            Time.timeScale = 1f;
            CleanupPersistentManagers();
            try
            {
                SceneManager.LoadScene("MainMenu");
            }
            catch
            {
                Debug.LogWarning("MainMenu scene not found. Creating fallback...");
                CleanupPersistentManagers();
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }

        private void CleanupPersistentManagers()
        {
            if (UIManager.Instance != null && UIManager.Instance.gameObject != null)
                DestroyImmediate(UIManager.Instance.gameObject);
            if (AudioManager.Instance != null && AudioManager.Instance.gameObject != null)
                DestroyImmediate(AudioManager.Instance.gameObject);
            if (FadeController.Instance != null && FadeController.Instance.gameObject != null)
                DestroyImmediate(FadeController.Instance.gameObject);
            if (MissionLogUI.Instance != null && MissionLogUI.Instance.gameObject != null)
                DestroyImmediate(MissionLogUI.Instance.gameObject);
            if (InputHandler.Instance != null && InputHandler.Instance.gameObject != null)
                DestroyImmediate(InputHandler.Instance.gameObject);
            if (WaypointSystem.Instance != null && WaypointSystem.Instance.gameObject != null)
                DestroyImmediate(WaypointSystem.Instance.gameObject);
            DestroyImmediate(gameObject);
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
