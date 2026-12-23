using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using DG.Tweening;

/// <summary>
/// Attached automatically to each spawned falling grocery item.
/// Uses IPointerDownHandler for instant mouse click & mobile touch response via Unity's EventSystem.
/// </summary>
public class GroceryItem : MonoBehaviour, IPointerDownHandler
{
    private GameManager gameManager;
    private GrocerySpawner spawner;
    private Image itemImage;
    private CanvasGroup canvasGroup;
    private RectTransform rectTransform;

    private bool isAngry;
    private float fallSpeed;
    private float despawnY;
    private float wobblePhase;
    private float wobbleSpeed;
    private bool isCollected;
    private Sequence feedbackSequence;

    public void Initialize(
        GameManager manager,
        GrocerySpawner ownerSpawner,
        Image image,
        CanvasGroup group,
        bool angry,
        float speed,
        float bottomLimitY)
    {
        gameManager = manager;
        spawner = ownerSpawner;
        itemImage = image;
        canvasGroup = group;
        rectTransform = GetComponent<RectTransform>();

        isAngry = angry;
        fallSpeed = speed;
        despawnY = bottomLimitY;

        wobblePhase = Random.Range(0f, Mathf.PI * 2f);
        wobbleSpeed = Random.Range(2.5f, 4.5f);
    }

    private void Update()
    {
        if (isCollected || gameManager == null || !gameManager.IsPlaying)
            return;

        // Fall downward (automatically stops when Time.timeScale == 0)
        Vector3 pos = rectTransform.localPosition;
        pos.y -= fallSpeed * Time.deltaTime;
        rectTransform.localPosition = pos;

        // Subtle playful wobble while falling
        wobblePhase += Time.deltaTime * wobbleSpeed;
        float angle = Mathf.Sin(wobblePhase) * (isAngry ? 10f : 6f);
        rectTransform.localRotation = Quaternion.Euler(0f, 0f, angle);

        // Check if item fell off the bottom of the screen
        if (pos.y < despawnY)
        {
            isCollected = true;

            if (!isAngry)
                gameManager.OnGoodItemMissed();

            Destroy(gameObject);
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (isCollected || gameManager == null || !gameManager.IsPlaying)
            return;

        isCollected = true;

        // Immediately disable raycast so rapid double-taps cannot register twice
        if (itemImage != null)
            itemImage.raycastTarget = false;

        if (isAngry)
        {
            if (spawner != null)
                spawner.SpawnFloatingPopup(rectTransform.localPosition, "-1 LIFE!", new Color(1f, 0.3f, 0.3f));

            gameManager.LoseLife(1);
            PlayAngryTapFeedback();
        }
        else
        {
            int points = gameManager.PointsPerGoodItem;

            if (spawner != null)
                spawner.SpawnFloatingPopup(rectTransform.localPosition, $"+{points}", new Color(0.25f, 1f, 0.5f));

            gameManager.AddScore(points);
            PlayGoodTapFeedback();
        }
    }

    private void PlayGoodTapFeedback()
    {
        // If the tap triggered Win, StopAndClear() is already cleaning this item up
        if (this == null || gameObject == null || gameManager == null || !gameManager.IsPlaying)
            return;

        feedbackSequence = DOTween.Sequence();
        feedbackSequence.Append(rectTransform.DOScale(1.3f, 0.18f).SetEase(Ease.OutBack));
        if (canvasGroup != null)
            feedbackSequence.Join(canvasGroup.DOFade(0f, 0.18f));
        feedbackSequence.OnComplete(() =>
        {
            if (gameObject != null)
                Destroy(gameObject);
        });
    }

    private void PlayAngryTapFeedback()
    {
        // If the tap triggered Game Over, StopAndClear() is already cleaning this item up
        if (this == null || gameObject == null || gameManager == null || !gameManager.IsPlaying)
            return;

        feedbackSequence = DOTween.Sequence();
        feedbackSequence.Append(rectTransform.DOShakePosition(0.22f, strength: 18f, vibrato: 20));
        if (canvasGroup != null)
            feedbackSequence.Join(canvasGroup.DOFade(0f, 0.22f));
        feedbackSequence.OnComplete(() =>
        {
            if (gameObject != null)
                Destroy(gameObject);
        });
    }

    private void OnDestroy()
    {
        // Clean up active DOTween animations to prevent missing-reference warnings
        if (feedbackSequence != null && feedbackSequence.IsActive())
            feedbackSequence.Kill();

        if (rectTransform != null) rectTransform.DOKill();
        if (canvasGroup != null) canvasGroup.DOKill();
        if (itemImage != null) itemImage.DOKill();

        if (spawner != null)
            spawner.UnregisterItem(this);
    }
}
