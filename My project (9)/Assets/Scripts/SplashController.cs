using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using DG.Tweening;

/// <summary>
/// Controls the Splash Screen DOTween sequence:
/// 1. Stylized Logo entrance with bounce & fade-in.
/// 2. Loading bar fill to 100%.
/// 3. Clear "Done" celebration animation (bar punch/scale + "READY!" text pop).
/// 4. Smooth fade-out and automatic transition to MainMenu.
/// </summary>
public class SplashController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private RectTransform logoRect;
    [SerializeField] private CanvasGroup logoCanvasGroup;
    [SerializeField] private Image loadingBarFill;
    [SerializeField] private RectTransform loadingBarContainer;
    [SerializeField] private TMP_Text readyText;
    [SerializeField] private CanvasGroup fadeOverlay;

    [Header("Timings")]
    [SerializeField] private float logoDuration = 0.85f;
    [SerializeField] private float loadDuration = 2.0f;
    [SerializeField] private float readyHoldDuration = 0.55f;
    [SerializeField] private float fadeOutDuration = 0.55f;
    [SerializeField] private string nextSceneName = "MainMenu";

    private Sequence splashSequence;

    private void Start()
    {
        Time.timeScale = 1f;

        Vector2 logoTargetPos = logoRect != null ? logoRect.anchoredPosition : Vector2.zero;

        // Initial states before entrance animation
        if (logoRect != null)
        {
            logoRect.localScale = Vector3.one * 0.55f;
            logoRect.anchoredPosition = logoTargetPos + new Vector2(0f, 60f);
        }

        if (logoCanvasGroup != null)
            logoCanvasGroup.alpha = 0f;

        if (loadingBarFill != null)
            loadingBarFill.fillAmount = 0f;

        if (loadingBarContainer != null)
            loadingBarContainer.localScale = Vector3.one;

        if (readyText != null)
        {
            readyText.text = "READY!";
            readyText.alpha = 0f;
            readyText.rectTransform.localScale = Vector3.one * 0.4f;
        }

        if (fadeOverlay != null)
        {
            fadeOverlay.alpha = 0f;
            fadeOverlay.blocksRaycasts = false;
        }

        PlaySplashSequence(logoTargetPos);
    }

    private void PlaySplashSequence(Vector2 logoTargetPos)
    {
        splashSequence = DOTween.Sequence();

        // 1. Logo entrance (Scale OutBack bounce + drop-in + Fade In)
        if (logoRect != null)
        {
            splashSequence.Append(logoRect.DOScale(1f, logoDuration).SetEase(Ease.OutBack));
            splashSequence.Join(logoRect.DOAnchorPos(logoTargetPos, logoDuration).SetEase(Ease.OutBounce));
        }

        if (logoCanvasGroup != null)
        {
            if (logoRect != null)
                splashSequence.Join(logoCanvasGroup.DOFade(1f, logoDuration * 0.75f));
            else
                splashSequence.Append(logoCanvasGroup.DOFade(1f, logoDuration * 0.75f));
        }

        // 2. Loading Bar fill 0% -> 100%
        if (loadingBarFill != null)
        {
            splashSequence.Append(loadingBarFill.DOFillAmount(1f, loadDuration).SetEase(Ease.InOutQuad));
        }

        // 3. Clear "Done" animation when bar hits 100%
        RectTransform barAnimTarget = loadingBarContainer != null
            ? loadingBarContainer
            : (loadingBarFill != null ? loadingBarFill.rectTransform : null);

        if (barAnimTarget != null)
        {
            splashSequence.Append(barAnimTarget.DOScale(1.12f, 0.18f).SetEase(Ease.OutBack));
            splashSequence.Append(barAnimTarget.DOScale(1f, 0.16f).SetEase(Ease.InOutSine));
            splashSequence.Join(barAnimTarget.DOPunchScale(Vector3.one * 0.10f, 0.30f, 6, 0.6f));
        }

        if (logoRect != null)
        {
            splashSequence.Join(logoRect.DOPunchScale(Vector3.one * 0.14f, 0.35f, 8, 0.8f));
        }

        // Pop in "READY!" text right as the bar completes
        if (readyText != null)
        {
            splashSequence.Join(readyText.DOFade(1f, 0.22f));
            splashSequence.Join(readyText.rectTransform.DOScale(1f, 0.35f).SetEase(Ease.OutBack));
            splashSequence.Append(readyText.rectTransform.DOPunchScale(Vector3.one * 0.16f, 0.28f, 6, 0.6f));
        }

        // Hold briefly so the "READY!" celebration is clearly visible
        splashSequence.AppendInterval(readyHoldDuration);

        // 4. Fade to dark and automatically load MainMenu
        if (fadeOverlay != null)
        {
            splashSequence.Append(fadeOverlay.DOFade(1f, fadeOutDuration));
        }

        splashSequence.OnComplete(() => SceneManager.LoadScene(nextSceneName));
    }

    private void OnDestroy()
    {
        if (splashSequence != null && splashSequence.IsActive())
            splashSequence.Kill();
    }
}
