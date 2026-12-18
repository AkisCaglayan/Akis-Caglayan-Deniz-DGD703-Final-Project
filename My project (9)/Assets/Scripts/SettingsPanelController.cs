using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class SettingsPanelController : MonoBehaviour
{
    [Header("Panel Animation")]
    [SerializeField] private CanvasGroup panelCanvasGroup;
    [SerializeField] private RectTransform panelRect;
    [SerializeField] private float openDuration = 0.3f;
    [SerializeField] private float closeDuration = 0.18f; // Kapanış daha hızlı

    [Header("Controls")]
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Toggle musicToggle;
    [SerializeField] private TMP_Dropdown qualityDropdown;
    [SerializeField] private Button backButton;

    private void Awake()
    {
        // Başlangıçta panel kapalı olsun
        panelCanvasGroup.alpha = 0f;
        panelCanvasGroup.interactable = false;
        panelCanvasGroup.blocksRaycasts = false;
        gameObject.SetActive(false);

        // Kontrolleri bağla
        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
        musicToggle.onValueChanged.AddListener(OnMusicToggled);
        qualityDropdown.onValueChanged.AddListener(OnQualityChanged);
        backButton.onClick.AddListener(ClosePanel);
    }

    public void OpenPanel()
    {
        gameObject.SetActive(true);
        panelRect.DOKill();
        panelCanvasGroup.DOKill();

        panelRect.localScale = Vector3.one * 0.85f;
        panelCanvasGroup.alpha = 0f;
        panelCanvasGroup.interactable = true;
        panelCanvasGroup.blocksRaycasts = true;

        panelRect.DOScale(1f, openDuration).SetEase(Ease.OutBack);
        panelCanvasGroup.DOFade(1f, openDuration);
    }

    public void ClosePanel()
    {
        panelRect.DOKill();
        panelCanvasGroup.DOKill();

        panelCanvasGroup.interactable = false;
        panelCanvasGroup.blocksRaycasts = false;

        panelRect.DOScale(0.85f, closeDuration).SetEase(Ease.InBack);
        panelCanvasGroup.DOFade(0f, closeDuration)
            .OnComplete(() => gameObject.SetActive(false));
    }

    private void OnVolumeChanged(float value)
    {
        AudioListener.volume = value;
    }

    private void OnMusicToggled(bool isOn)
    {
        // İleride AudioSource eklersen buraya bağlayabilirsin
        Debug.Log("Music Enabled: " + isOn);
    }

    private void OnQualityChanged(int index)
    {
        QualitySettings.SetQualityLevel(index);
    }
}
