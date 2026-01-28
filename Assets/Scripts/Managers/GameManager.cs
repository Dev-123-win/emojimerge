using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int Score { get; private set; }
    public int HighScore { get; private set; }
    public int HammerCount { get; private set; }

    public UnityEvent OnScoreChanged;
    public UnityEvent OnHammerCountChanged;
    public UnityEvent OnGameOver;
    public UnityEvent OnGameStarted;
    public UnityEvent<bool> OnPauseToggled;

    public bool IsGameActive { get; private set; }
    public bool IsPaused { get; private set; }
    private bool isGameOver = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        HighScore = PlayerPrefs.GetInt("HighScore", 0);

        // Force Portrait Mode for Mobile
        Screen.orientation = ScreenOrientation.Portrait;
        Screen.autorotateToLandscapeLeft = false;
        Screen.autorotateToLandscapeRight = false;
        Screen.autorotateToPortraitUpsideDown = false;
        Screen.autorotateToPortrait = true;
    }

    public void StartGame()
    {
        Score = 0;
        isGameOver = false;
        IsGameActive = true;
        IsPaused = false;
        Time.timeScale = 1;
        OnGameStarted?.Invoke();
        OnScoreChanged?.Invoke();
    }

    public void TogglePause()
    {
        if (!IsGameActive || isGameOver) return;
        
        IsPaused = !IsPaused;
        Time.timeScale = IsPaused ? 0 : 1;
        OnPauseToggled?.Invoke(IsPaused);
    }

    public void AddScore(int amount)
    {
        if (isGameOver) return;
        Score += amount;
        if (Score > HighScore)
        {
            HighScore = Score;
            PlayerPrefs.SetInt("HighScore", HighScore);
        }
        OnScoreChanged?.Invoke();
    }

    public void AddHammer(int count)
    {
        HammerCount += count;
        OnHammerCountChanged?.Invoke();
    }

    public bool UseHammer()
    {
        if (HammerCount > 0)
        {
            HammerCount--;
            OnHammerCountChanged?.Invoke();
            return true;
        }
        return false;
    }

    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;
        IsGameActive = false;
        OnGameOver?.Invoke();
        if (AdManager.Instance != null) AdManager.Instance.ShowInterstitial();
    }

    public void StopGame()
    {
        isGameOver = false;
        IsGameActive = false;
        IsPaused = false;
        Time.timeScale = 1;
    }

    public void RestartGame()
    {
        Time.timeScale = 1;
        IsGameActive = false;
        IsPaused = false;
        isGameOver = false;
        
        // Ensure tweens are dead
        LeanTween.cancelAll();
        
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
}
