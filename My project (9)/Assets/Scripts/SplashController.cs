using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class SplashController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private RectTransform logoRect;
    [SerializeField] private CanvasGroup logoCanvasGroup;
    [SerializeField] private Image loadingBarFill;
    [SerializeField] private CanvasGroup fadeOverlay;

    [Header("Timings")]
    [SerializeField] private float logoDuration = 0.8f;
    [SerializeField] private float loadDuration = 2.0f;
    [SerializeField] private float fadeOutDuration = 0.6f;
    [SerializeField] private string nextSceneName = "MainMenu";

    private void Start()
    {
        // Başlangıç durumları
        logoRect.localScale = Vector3.one * 0.7f;
        logoCanvasGroup.alpha = 0f;
        loadingBarFill.fillAmount = 0f;
        fadeOverlay.alpha = 0f;

        PlaySplashSequence();
    }

    private void PlaySplashSequence()
    {
        Sequence seq = DOTween.Sequence();

        // 1. Logo animasyonu (Scale + Fade In)
        seq.Append(logoRect.DOScale(1f, logoDuration).SetEase(Ease.OutBack));
        seq.Join(logoCanvasGroup.DOFade(1f, logoDuration));

        // 2. Loading Bar dolumu
        seq.Append(loadingBarFill.DOFillAmount(1f, loadDuration).SetEase(Ease.InOutQuad));

        // 3. "Done" animasyonu (Logo ve Bar aynı anda punch yapar)
        seq.Append(logoRect.DOPunchScale(Vector3.one * 0.12f, 0.35f, 8, 1f));
        seq.Join(loadingBarFill.rectTransform.DOPunchScale(Vector3.one * 0.08f, 0.35f, 8, 1f));

        // 4. Ekran kararır ve MainMenu otomatik açılır
        seq.AppendInterval(0.2f);
        seq.Append(fadeOverlay.DOFade(1f, fadeOutDuration));
        seq.OnComplete(() => SceneManager.LoadScene(nextSceneName));
    }
}
