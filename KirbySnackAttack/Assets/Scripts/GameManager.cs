using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum GameState
    {
        Title,
        Playing,
        GameOver
    }

    [Header("Game Settings")]
    [SerializeField] private int startingLives = 3;

    public int Score { get; private set; }
    public int Lives { get; private set; }
    public int HighScore { get; private set; }

    public GameState CurrentState { get; private set; }

    private PlayerControls controls;

    private const string HighScoreKey = "KirbySnackAttack_HighScore";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        controls = new PlayerControls();

        controls.Gameplay.Fly.performed += OnFlyPressed;

        HighScore = PlayerPrefs.GetInt(HighScoreKey, 0);
    }

    private void OnEnable()
    {
        controls.Gameplay.Enable();
    }

    private void OnDisable()
    {
        controls.Gameplay.Disable();
    }

    private void Start()
    {
        ShowTitleScreen();
    }

    private void OnFlyPressed(InputAction.CallbackContext context)
    {
        if (CurrentState == GameState.Title)
        {
            StartGame();
        }
        else if (CurrentState == GameState.GameOver)
        {
            RestartGame();
        }
    }

    public void ShowTitleScreen()
    {
        CurrentState = GameState.Title;

        Score = 0;
        Lives = startingLives;
    }

    public void StartGame()
    {
        CurrentState = GameState.Playing;

        Score = 0;
        Lives = startingLives;

        UIManager.Instance.ShowGameplayUI();
    }

    public void AddScore(int amount)
    {
        if (CurrentState != GameState.Playing)
            return;

        Score += amount;

        if (Score > HighScore)
        {
            HighScore = Score;

            PlayerPrefs.SetInt(
                HighScoreKey,
                HighScore
            );

            PlayerPrefs.Save();
        }

        UIManager.Instance.UpdateScore(Score);
        UIManager.Instance.UpdateHighScore(HighScore);
    }

    public void LoseLife()
    {
        if (CurrentState != GameState.Playing)
            return;

        Lives--;

        UIManager.Instance.UpdateLives(Lives);

        if (Lives <= 0)
        {
            GameOver();
        }
    }

    private void GameOver()
    {
        CurrentState = GameState.GameOver;

        UIManager.Instance.ShowGameOverUI(
            Score,
            HighScore
        );
    }

    private void RestartGame()
    {
        Scene currentScene = SceneManager.GetActiveScene();

        SceneManager.LoadScene(
            currentScene.buildIndex
        );
    }
}