using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Screens")]
    [SerializeField] private GameObject titleScreen;
    [SerializeField] private GameObject gameplayUI;
    [SerializeField] private GameObject gameOverScreen;

    [Header("Gameplay UI")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text highScoreText;
    [SerializeField] private TMP_Text livesText;

    [Header("Game Over UI")]
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text finalHighScoreText;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        ShowTitleUI();
    }

    public void ShowTitleUI()
    {
        titleScreen.SetActive(true);
        gameplayUI.SetActive(false);
        gameOverScreen.SetActive(false);
    }

    public void ShowGameplayUI()
    {
        titleScreen.SetActive(false);
        gameplayUI.SetActive(true);
        gameOverScreen.SetActive(false);

        UpdateScore(GameManager.Instance.Score);
        UpdateHighScore(GameManager.Instance.HighScore);
        UpdateLives(GameManager.Instance.Lives);
    }

    public void ShowGameOverUI(
        int finalScore,
        int highScore)
    {
        titleScreen.SetActive(false);
        gameplayUI.SetActive(false);
        gameOverScreen.SetActive(true);

        finalScoreText.text =
            "SCORE\n" + finalScore.ToString("D6");

        finalHighScoreText.text =
            "BEST\n" + highScore.ToString("D6");
    }

    public void UpdateScore(int score)
    {
        scoreText.text =
            "SCORE: " + score.ToString("D6");
    }

    public void UpdateHighScore(int highScore)
    {
        highScoreText.text =
            "BEST: " + highScore.ToString("D6");
    }

    public void UpdateLives(int lives)
    {
        string hearts = "";

        for (int i = 0; i < 3; i++)
        {
            if (i < lives)
                hearts += "* ";
            else
                hearts += "- ";
        }

        livesText.text = hearts;
    }
}