using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

/// <summary>
/// Manages all Game scene UI hooks (HUD texts/hearts, Pause, Settings, Win, and Game Over panels)
/// with unscaled DOTween animations so panels and HUD juice animate smoothly even when Time.timeScale == 0.
/// All UI references are optional and null-safe.
/// </summary>
public class GameplayUIController : MonoBehaviour
{
    [Header("HUD References")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text timerText;
    [Tooltip("Optional text display for remaining lives (e.g., 'Lives: 3').")]
    [SerializeField] private TMP_Text livesText;
    [Tooltip("Optional heart Image icons (assign 3 hearts if using icons instead of/with text).")]
    [SerializeField] private Image[] heartIcons;
    [SerializeField] private Button pauseButton;

    [Header("Overlay Panels")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private SettingsPanelController settingsPanelController;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Final Score Texts")]
    [SerializeField] private TMP_Text winFinalScoreText;
    [SerializeField] private TMP_Text gameOverFinalScoreText;

    [Header("Optional Panel Buttons (Auto-wired if OnClick is empty in Inspector)")]
    [SerializeField] private Button pauseResumeButton;
    [SerializeField] private Button pauseSettingsButton;
    [SerializeField] private Button pauseRestartButton;
    [SerializeField] private Button pauseMainMenuButton;
    [SerializeField] private Button winRestartButton;
    [SerializeField] private Button winMainMenuButton;
    [SerializeField] private Button gameOverRestartButton;
    [SerializeField] private Button gameOverMainMenuButton;

    [Header("Visual Polish (Playful UI DOTween Juice)")]
    [SerializeField] private float panelAnimDuration = 0.28f;
    [SerializeField] private Color normalTimerColor = Color.white;
    [SerializeField] private Color urgentTimerColor = new Color(1f, 0.35f, 0.35f, 1f);
    [SerializeField] private Color scoreGainFlashColor = new Color(0.28f, 1f, 0.55f, 1f);
    [SerializeField] private Color lifeLossFlashColor = new Color(1f, 0.12f, 0.12f, 1f);
    [SerializeField] private Color activeHeartColor = Color.white;
    [SerializeField] private Color lostHeartColor = new Color(0.25f, 0.25f, 0.25f, 0.35f);

    private GameManager gameManager;
    private bool buttonsWired;

    // Cached initial visual states so rapid DOTween animations never drift
    private Color scoreBaseColor = new Color(1f, 0.94f, 0.55f, 1f);
    private Color livesBaseColor = new Color(1f, 0.45f, 0.45f, 1f);
    private Vector2 livesBaseAnchoredPos;
    private bool baseStatesCached;

    // -------------------------------------------------------------------------
    // Initialization
    // -------------------------------------------------------------------------

    /// <summary>
    /// Called by GameManager at the start of a run to reset HUD and hide overlay panels.
    /// </summary>
    public void InitializeHUD(
        GameManager manager,
        int initialScore,
        int targetScore,
        int initialLives,
        int maxLives,
        float initialTime)
    {
        gameManager = manager;

        CacheBaseStatesOnce();
        WireButtonsOnce();

        // Hide all overlay panels at game start (lets you keep them visible while designing in Editor)
        HidePanelImmediate(pausePanel);
        if (settingsPanelController != null)
            settingsPanelController.CloseImmediate();
        HidePanelImmediate(winPanel);
        HidePanelImmediate(gameOverPanel);

        UpdateScore(initialScore, targetScore, animate: false);
        UpdateLives(initialLives, maxLives, animate: false);
        UpdateTimer(initialTime);
    }

    private void CacheBaseStatesOnce()
    {
        if (baseStatesCached)
            return;

        baseStatesCached = true;

        if (scoreText != null)
            scoreBaseColor = scoreText.color;

        if (livesText != null)
        {
            livesBaseColor = livesText.color;
            livesBaseAnchoredPos = livesText.rectTransform.anchoredPosition;
        }
    }

    private void WireButtonsOnce()
    {
        if (buttonsWired || gameManager == null)
            return;

        buttonsWired = true;

        // Only auto-bind if the Inspector OnClick() list is empty, preventing double-invocation bugs!
        BindIfEmpty(pauseButton, gameManager.TogglePause);
        BindIfEmpty(pauseResumeButton, gameManager.ResumeGame);
        BindIfEmpty(pauseSettingsButton, OpenSettings);
        BindIfEmpty(pauseRestartButton, gameManager.RestartGame);
        BindIfEmpty(pauseMainMenuButton, gameManager.ReturnToMainMenu);
        BindIfEmpty(winRestartButton, gameManager.RestartGame);
        BindIfEmpty(winMainMenuButton, gameManager.ReturnToMainMenu);
        BindIfEmpty(gameOverRestartButton, gameManager.RestartGame);
        BindIfEmpty(gameOverMainMenuButton, gameManager.ReturnToMainMenu);
    }

    private static void BindIfEmpty(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button != null && button.onClick.GetPersistentEventCount() == 0)
            button.onClick.AddListener(action);
    }

    // -------------------------------------------------------------------------
    // HUD Updates with DOTween Value-Change Juice
    // -------------------------------------------------------------------------

    public void UpdateScore(int score, int targetScore, bool animate = true)
    {
        if (scoreText == null)
            return;

        scoreText.text = $"Score: {score} / {targetScore}";

        if (animate)
        {
            // Punch scale + crisp green flash back to base color
            scoreText.rectTransform.DOKill(true);
            scoreText.rectTransform.localScale = Vector3.one;
            scoreText.rectTransform
                .DOPunchScale(Vector3.one * 0.24f, 0.28f, 6, 0.55f)
                .SetUpdate(true);

            scoreText.DOKill();
            scoreText.color = scoreGainFlashColor;
            scoreText.DOColor(scoreBaseColor, 0.35f).SetUpdate(true);
        }
    }

    public void UpdateTimer(float remainingSeconds)
    {
        if (timerText == null)
            return;

        int seconds = Mathf.CeilToInt(Mathf.Max(0f, remainingSeconds));
        timerText.text = $"00:{seconds:00}";
        timerText.color = remainingSeconds <= 5f ? urgentTimerColor : normalTimerColor;
    }

    public void UpdateLives(int currentLives, int maxLives, bool animate = true)
    {
        if (livesText != null)
        {
            livesText.text = $"Lives: {currentLives}";

            if (animate)
            {
                // Reset to cached position before shaking so rapid hits never cause drift
                livesText.rectTransform.DOKill();
                livesText.rectTransform.anchoredPosition = livesBaseAnchoredPos;
                livesText.rectTransform
                    .DOShakeAnchorPos(0.32f, strength: new Vector2(18f, 10f), vibrato: 22, randomness: 90f, snapping: false, fadeOut: true)
                    .SetUpdate(true)
                    .OnComplete(() =>
                    {
                        if (livesText != null)
                            livesText.rectTransform.anchoredPosition = livesBaseAnchoredPos;
                    });

                // Bright red damage flash back to base color
                livesText.DOKill();
                livesText.color = lifeLossFlashColor;
                livesText.DOColor(livesBaseColor, 0.40f).SetUpdate(true);
            }
        }

        if (heartIcons != null && heartIcons.Length > 0)
        {
            for (int i = 0; i < heartIcons.Length; i++)
            {
                if (heartIcons[i] == null)
                    continue;

                bool isAlive = i < currentLives;
                heartIcons[i].DOKill();
                heartIcons[i].rectTransform.DOKill();

                if (animate)
                {
                    heartIcons[i].DOColor(isAlive ? activeHeartColor : lostHeartColor, 0.2f).SetUpdate(true);
                    heartIcons[i].rectTransform
                        .DOScale(isAlive ? 1f : 0.78f, 0.2f)
                        .SetEase(Ease.OutBack)
                        .SetUpdate(true);
                }
                else
                {
                    heartIcons[i].color = isAlive ? activeHeartColor : lostHeartColor;
                    heartIcons[i].rectTransform.localScale = Vector3.one * (isAlive ? 1f : 0.78f);
                }
            }
        }
    }

    // -------------------------------------------------------------------------
    // Panel Transitions (Unscaled DOTween so animations play while paused!)
    // -------------------------------------------------------------------------

    public void ShowPausePanel(bool show)
    {
        if (!show && settingsPanelController != null)
            settingsPanelController.CloseImmediate();

        if (pausePanel == null)
            return;

        if (show)
            OpenPanelAnimated(pausePanel);
        else
            ClosePanelAnimated(pausePanel);
    }

    public void OpenSettings()
    {
        if (settingsPanelController != null)
            settingsPanelController.OpenPanel();
    }

    public void CloseSettings()
    {
        if (settingsPanelController != null)
            settingsPanelController.ClosePanel();
    }

    public void ShowWinPanel(int finalScore)
    {
        if (settingsPanelController != null)
            settingsPanelController.CloseImmediate();

        HidePanelImmediate(pausePanel);
        HidePanelImmediate(gameOverPanel);

        if (winFinalScoreText != null)
            winFinalScoreText.text = $"Final Score: {finalScore}";

        if (winPanel != null)
            OpenPanelAnimated(winPanel);
    }

    public void ShowGameOverPanel(int finalScore)
    {
        if (settingsPanelController != null)
            settingsPanelController.CloseImmediate();

        HidePanelImmediate(pausePanel);
        HidePanelImmediate(winPanel);

        if (gameOverFinalScoreText != null)
            gameOverFinalScoreText.text = $"Final Score: {finalScore}";

        if (gameOverPanel != null)
            OpenPanelAnimated(gameOverPanel);
    }

    private void OpenPanelAnimated(GameObject panel)
    {
        panel.SetActive(true);

        RectTransform rect = panel.GetComponent<RectTransform>();
        CanvasGroup cg = panel.GetComponent<CanvasGroup>();

        if (rect != null)
        {
            rect.DOKill();
            rect.localScale = Vector3.one * 0.85f;
            rect.DOScale(1f, panelAnimDuration)
                .SetEase(Ease.OutBack)
                .SetUpdate(true);
        }

        if (cg != null)
        {
            cg.DOKill();
            cg.alpha = 0f;
            cg.interactable = true;
            cg.blocksRaycasts = true;
            cg.DOFade(1f, panelAnimDuration).SetUpdate(true);
        }
    }

    private void ClosePanelAnimated(GameObject panel)
    {
        RectTransform rect = panel.GetComponent<RectTransform>();
        CanvasGroup cg = panel.GetComponent<CanvasGroup>();

        if (cg != null)
        {
            cg.DOKill();
            cg.interactable = false;
            cg.blocksRaycasts = false;
            cg.DOFade(0f, panelAnimDuration * 0.65f)
                .SetUpdate(true)
                .OnComplete(() => panel.SetActive(false));

            if (rect != null)
            {
                rect.DOKill();
                rect.DOScale(0.85f, panelAnimDuration * 0.65f)
                    .SetEase(Ease.InBack)
                    .SetUpdate(true);
            }
        }
        else
        {
            if (rect != null) rect.DOKill();
            panel.SetActive(false);
        }
    }

    private static void HidePanelImmediate(GameObject panel)
    {
        if (panel == null)
            return;

        RectTransform rect = panel.GetComponent<RectTransform>();
        if (rect != null)
        {
            rect.DOKill();
            rect.localScale = Vector3.one;
        }

        CanvasGroup cg = panel.GetComponent<CanvasGroup>();
        if (cg != null)
        {
            cg.DOKill();
            cg.alpha = 0f;
            cg.interactable = false;
            cg.blocksRaycasts = false;
        }

        panel.SetActive(false);
    }

    // -------------------------------------------------------------------------
    // Public Forwarding Methods (Convenience for Inspector Button OnClick hooks)
    // -------------------------------------------------------------------------

    public void TogglePause() => ResolveManager()?.TogglePause();
    public void ResumeGame() => ResolveManager()?.ResumeGame();
    public void RestartGame() => ResolveManager()?.RestartGame();
    public void ReturnToMainMenu() => ResolveManager()?.ReturnToMainMenu();

    private GameManager ResolveManager()
    {
        if (gameManager == null)
            gameManager = GameManager.Instance != null ? GameManager.Instance : FindFirstObjectByType<GameManager>();
        return gameManager;
    }
}
