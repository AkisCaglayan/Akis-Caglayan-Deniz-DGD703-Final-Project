using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

/// <summary>
/// Controls the Settings overlay panel in both MainMenu and Game (Pause) scenes.
/// Uses unscaled DOTween animations (.SetUpdate(true)) so it animates smoothly even when Time.timeScale == 0.
/// </summary>
public class SettingsPanelController : MonoBehaviour
{
    [Header("Panel Animation")]
    [SerializeField] private CanvasGroup panelCanvasGroup;
    [SerializeField] private RectTransform panelRect;
    [SerializeField] private float openDuration = 0.28f;
    [SerializeField] private float closeDuration = 0.18f;

    [Header("Controls")]
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Toggle musicToggle;
    [SerializeField] private TMP_Dropdown qualityDropdown;
    [SerializeField] private Button backButton;

    private bool controlsBound;
    private bool isOpeningOrOpen;

    public bool IsOpen => isOpeningOrOpen && gameObject.activeInHierarchy;

    private void Awake()
    {
        BindControlsOnce();

        // Only auto-hide on Awake if OpenPanel() didn't just activate us from an inactive scene state
        if (!isOpeningOrOpen)
        {
            HideImmediateInternal();
        }
    }

    private void BindControlsOnce()
    {
        if (controlsBound)
            return;

        controlsBound = true;

        if (panelCanvasGroup == null)
            panelCanvasGroup = GetComponent<CanvasGroup>();

        if (panelRect == null)
            panelRect = GetComponent<RectTransform>();

        if (volumeSlider != null)
        {
            volumeSlider.SetValueWithoutNotify(AudioListener.volume);
            volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
        }

        if (musicToggle != null)
        {
            bool musicOn = PlayerPrefs.GetInt("MusicEnabled", 1) == 1;
            musicToggle.SetIsOnWithoutNotify(musicOn);
            UpdateMusicToggleLabel(musicOn);
            musicToggle.onValueChanged.AddListener(OnMusicToggled);
        }

        if (qualityDropdown != null)
        {
            int level = Mathf.Clamp(QualitySettings.GetQualityLevel(), 0, Mathf.Max(0, qualityDropdown.options.Count - 1));
            qualityDropdown.SetValueWithoutNotify(level);
            qualityDropdown.onValueChanged.AddListener(OnQualityChanged);
        }

        if (backButton != null && backButton.onClick.GetPersistentEventCount() == 0)
        {
            backButton.onClick.AddListener(ClosePanel);
        }
    }

    public void OpenPanel()
    {
        isOpeningOrOpen = true;
        gameObject.SetActive(true);
        BindControlsOnce();

        // Keep controls synced with live settings
        if (volumeSlider != null)
            volumeSlider.SetValueWithoutNotify(AudioListener.volume);

        if (musicToggle != null)
        {
            bool musicOn = PlayerPrefs.GetInt("MusicEnabled", 1) == 1;
            musicToggle.SetIsOnWithoutNotify(musicOn);
            UpdateMusicToggleLabel(musicOn);
        }

        if (panelRect != null)
        {
            panelRect.DOKill();
            panelRect.localScale = Vector3.one * 0.85f;
            panelRect.DOScale(1f, openDuration)
                .SetEase(Ease.OutBack)
                .SetUpdate(true);
        }

        if (panelCanvasGroup != null)
        {
            panelCanvasGroup.DOKill();
            panelCanvasGroup.alpha = 0f;
            panelCanvasGroup.interactable = true;
            panelCanvasGroup.blocksRaycasts = true;
            panelCanvasGroup.DOFade(1f, openDuration).SetUpdate(true);
        }
    }

    public void ClosePanel()
    {
        isOpeningOrOpen = false;

        if (panelRect != null)
        {
            panelRect.DOKill();
            panelRect.DOScale(0.85f, closeDuration)
                .SetEase(Ease.InBack)
                .SetUpdate(true);
        }

        if (panelCanvasGroup != null)
        {
            panelCanvasGroup.DOKill();
            panelCanvasGroup.interactable = false;
            panelCanvasGroup.blocksRaycasts = false;
            panelCanvasGroup.DOFade(0f, closeDuration)
                .SetUpdate(true)
                .OnComplete(() => gameObject.SetActive(false));
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    public void CloseImmediate()
    {
        isOpeningOrOpen = false;
        HideImmediateInternal();
    }

    private void HideImmediateInternal()
    {
        if (panelRect != null)
        {
            panelRect.DOKill();
            panelRect.localScale = Vector3.one;
        }

        if (panelCanvasGroup != null)
        {
            panelCanvasGroup.DOKill();
            panelCanvasGroup.alpha = 0f;
            panelCanvasGroup.interactable = false;
            panelCanvasGroup.blocksRaycasts = false;
        }

        gameObject.SetActive(false);
    }

    private void OnVolumeChanged(float value)
    {
        AudioListener.volume = value;
    }

    private void OnMusicToggled(bool isOn)
    {
        PlayerPrefs.SetInt("MusicEnabled", isOn ? 1 : 0);
        UpdateMusicToggleLabel(isOn);
        Debug.Log("Music Enabled: " + isOn);
    }

    private void UpdateMusicToggleLabel(bool isOn)
    {
        if (musicToggle == null)
            return;

        TMP_Text statusLabel = musicToggle.GetComponentInChildren<TMP_Text>(true);
        if (statusLabel != null)
        {
            statusLabel.text = isOn ? "ON" : "OFF";
            statusLabel.color = isOn
                ? new Color(0.18f, 0.80f, 0.44f, 1f)
                : new Color(1.00f, 0.45f, 0.45f, 1f);
        }
    }

    private void OnQualityChanged(int index)
    {
        QualitySettings.SetQualityLevel(index);
    }

    private void OnDestroy()
    {
        if (panelRect != null) panelRect.DOKill();
        if (panelCanvasGroup != null) panelCanvasGroup.DOKill();
    }
}
