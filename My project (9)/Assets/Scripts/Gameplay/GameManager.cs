using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Core state controller for the "Angry Groceries Rush" mini-game.
/// Handles Score, Lives, 30-second Timer, Pause, Win/Game Over transitions,
/// scene loading (with safe Time.timeScale reset), and instructor demo shortcuts (W / L).
/// </summary>
public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        Playing,
        Paused,
        Won,
        GameOver
    }

    public static GameManager Instance { get; private set; }

    [Header("Core References (Auto-found if left empty)")]
    [SerializeField] private GameplayUIController uiController;
    [SerializeField] private GrocerySpawner spawner;

    [Header("Gameplay Rules")]
    [SerializeField] private int targetScore = 100;
    [SerializeField] private int pointsPerGoodItem = 10;
    [SerializeField] private int startingLives = 3;
    [SerializeField] private float gameDurationSeconds = 30f;
    [Tooltip("If true, letting a green/good grocery fall off the bottom also costs 1 life.")]
    [SerializeField] private bool loseLifeOnMissedGoodItem = true;

    [Header("Scene Navigation")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Header("Instructor Demo Shortcuts")]
    [Tooltip("Press W = Instant Win, L = Instant Game Over, Escape = Toggle Pause.")]
    [SerializeField] private bool enableDebugShortcuts = true;

    // Runtime state
    public GameState CurrentState { get; private set; } = GameState.Playing;
    public int Score { get; private set; }
    public int Lives { get; private set; }
    public float RemainingTime { get; private set; }
    public int TargetScore => targetScore;
    public int PointsPerGoodItem => pointsPerGoodItem;
    public bool IsPlaying => CurrentState == GameState.Playing;

    // Optional C# events for any custom UI/animation hooks
    public event Action<int, int> OnScoreChanged;
    public event Action<int, int> OnLivesChanged;
    public event Action<float> OnTimerChanged;
    public event Action<bool> OnPauseChanged;
    public event Action<int> OnGameWon;
    public event Action<int> OnGameOver;

    private void Awake()
    {
        Instance = this;

        // Always start gameplay with normal time scale
        Time.timeScale = 1f;

        // Auto-resolve sibling/scene references if user didn't drag them in Inspector
        if (uiController == null)
            uiController = FindFirstObjectByType<GameplayUIController>();

        if (spawner == null)
            spawner = FindFirstObjectByType<GrocerySpawner>();
    }

    private void Start()
    {
        StartNewRun();
    }

    private void Update()
    {
        HandleDebugShortcuts();

        if (CurrentState != GameState.Playing)
            return;

        // Countdown timer (automatically pauses when Time.timeScale == 0)
        RemainingTime -= Time.deltaTime;
        if (RemainingTime <= 0f)
        {
            RemainingTime = 0f;
            NotifyTimerChanged();
            TriggerWin();
            return;
        }

        NotifyTimerChanged();
    }

    private void OnDestroy()
    {
        // Safety net so leaving Play Mode or changing scenes never leaves Time.timeScale frozen at 0
        if (Instance == this)
        {
            Time.timeScale = 1f;
            Instance = null;
        }
    }

    /// <summary>
    /// Initializes score, lives, timer, UI panels, and starts grocery spawning.
    /// </summary>
    private void StartNewRun()
    {
        Time.timeScale = 1f;
        CurrentState = GameState.Playing;
        Score = 0;
        Lives = startingLives;
        RemainingTime = gameDurationSeconds;

        if (uiController != null)
            uiController.InitializeHUD(this, Score, targetScore, Lives, startingLives, RemainingTime);

        if (spawner != null)
            spawner.BeginSpawning(this);
    }

    // -------------------------------------------------------------------------
    // Gameplay Actions (called by GroceryItem)
    // -------------------------------------------------------------------------

    /// <summary>
    /// Called when the player taps a green/good grocery.
    /// </summary>
    public void AddScore(int amount)
    {
        if (CurrentState != GameState.Playing)
            return;

        Score += amount;
        OnScoreChanged?.Invoke(Score, targetScore);

        if (uiController != null)
            uiController.UpdateScore(Score, targetScore, animate: true);

        if (Score >= targetScore)
            TriggerWin();
    }

    /// <summary>
    /// Called when the player taps a red/angry grocery or misses a good grocery.
    /// </summary>
    public void LoseLife(int amount = 1)
    {
        if (CurrentState != GameState.Playing)
            return;

        Lives = Mathf.Max(0, Lives - amount);
        OnLivesChanged?.Invoke(Lives, startingLives);

        if (uiController != null)
            uiController.UpdateLives(Lives, startingLives, animate: true);

        if (Lives <= 0)
            TriggerGameOver();
    }

    /// <summary>
    /// Called when a green/good grocery falls past the bottom of the screen.
    /// </summary>
    public void OnGoodItemMissed()
    {
        if (loseLifeOnMissedGoodItem)
            LoseLife(1);
    }

    // -------------------------------------------------------------------------
    // Pause, Win, Game Over & Scene Navigation (Hookable from UI Buttons)
    // -------------------------------------------------------------------------

    /// <summary>
    /// Toggles between Playing and Paused states. Safe to bind directly to the Pause button.
    /// </summary>
    public void TogglePause()
    {
        if (CurrentState == GameState.Playing)
        {
            CurrentState = GameState.Paused;
            Time.timeScale = 0f;

            if (spawner != null)
                spawner.SetSpawningActive(false);

            if (uiController != null)
                uiController.ShowPausePanel(true);

            OnPauseChanged?.Invoke(true);
        }
        else if (CurrentState == GameState.Paused)
        {
            ResumeGame();
        }
    }

    /// <summary>
    /// Resumes the game from the Pause screen. Safe to bind directly to the Resume button.
    /// </summary>
    public void ResumeGame()
    {
        if (CurrentState != GameState.Paused)
            return;

        CurrentState = GameState.Playing;
        Time.timeScale = 1f;

        if (spawner != null)
            spawner.SetSpawningActive(true);

        if (uiController != null)
            uiController.ShowPausePanel(false);

        OnPauseChanged?.Invoke(false);
    }

    /// <summary>
    /// Ends the run in Victory, stops spawning, freezes gameplay, and shows the Win panel.
    /// </summary>
    public void TriggerWin()
    {
        if (CurrentState == GameState.Won || CurrentState == GameState.GameOver)
            return;

        CurrentState = GameState.Won;
        Time.timeScale = 0f;

        if (spawner != null)
            spawner.StopAndClear();

        if (uiController != null)
            uiController.ShowWinPanel(Score);

        OnGameWon?.Invoke(Score);
    }

    /// <summary>
    /// Ends the run in Game Over, stops spawning, freezes gameplay, and shows the Game Over panel.
    /// </summary>
    public void TriggerGameOver()
    {
        if (CurrentState == GameState.Won || CurrentState == GameState.GameOver)
            return;

        CurrentState = GameState.GameOver;
        Time.timeScale = 0f;

        if (spawner != null)
            spawner.StopAndClear();

        if (uiController != null)
            uiController.ShowGameOverPanel(Score);

        OnGameOver?.Invoke(Score);
    }

    /// <summary>
    /// Resets Time.timeScale to 1 and reloads the current Game scene.
    /// </summary>
    public void RestartGame()
    {
        Time.timeScale = 1f;
        DOTween.KillAll();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    /// <summary>
    /// Resets Time.timeScale to 1 and returns to the MainMenu scene.
    /// </summary>
    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        DOTween.KillAll();
        SceneManager.LoadScene(mainMenuSceneName);
    }

    // -------------------------------------------------------------------------
    // Helpers & Instructor Demo Shortcuts (Unity 6 Input System compatible)
    // -------------------------------------------------------------------------

    private void NotifyTimerChanged()
    {
        OnTimerChanged?.Invoke(RemainingTime);

        if (uiController != null)
            uiController.UpdateTimer(RemainingTime);
    }

    private void HandleDebugShortcuts()
    {
        if (!enableDebugShortcuts)
            return;

        // Allow W / L demo shortcuts while Playing or Paused so presentation never gets stuck
        if (CurrentState == GameState.Playing || CurrentState == GameState.Paused)
        {
            if (IsKeyPressedThisFrame(DebugKey.Win))
            {
                Debug.Log("[Demo Shortcut] W pressed -> Instant Win");
                TriggerWin();
                return;
            }

            if (IsKeyPressedThisFrame(DebugKey.Lose))
            {
                Debug.Log("[Demo Shortcut] L pressed -> Instant Game Over");
                Lives = 0;
                if (uiController != null)
                    uiController.UpdateLives(Lives, startingLives, animate: false);
                TriggerGameOver();
                return;
            }

            if (IsKeyPressedThisFrame(DebugKey.Pause))
            {
                TogglePause();
            }
        }
    }

    private enum DebugKey { Win, Lose, Pause }

    private static bool IsKeyPressedThisFrame(DebugKey key)
    {
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current == null)
            return false;

        switch (key)
        {
            case DebugKey.Win:   return Keyboard.current.wKey.wasPressedThisFrame;
            case DebugKey.Lose:  return Keyboard.current.lKey.wasPressedThisFrame;
            case DebugKey.Pause: return Keyboard.current.escapeKey.wasPressedThisFrame;
            default:             return false;
        }
#else
        switch (key)
        {
            case DebugKey.Win:   return Input.GetKeyDown(KeyCode.W);
            case DebugKey.Lose:  return Input.GetKeyDown(KeyCode.L);
            case DebugKey.Pause: return Input.GetKeyDown(KeyCode.Escape);
            default:             return false;
        }
#endif
    }
}
