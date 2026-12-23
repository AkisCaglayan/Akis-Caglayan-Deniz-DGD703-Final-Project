using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

/// <summary>
/// Spawns self-contained, zero-asset UI grocery items inside a PlayArea RectTransform.
/// Works seamlessly on mobile portrait/landscape resolutions and with Unity 6's New Input System.
/// </summary>
public class GrocerySpawner : MonoBehaviour
{
    [Header("Play Area")]
    [Tooltip("Full-screen UI container (placed behind HUD & Panels) where groceries spawn and fall.")]
    [SerializeField] private RectTransform playArea;

    [Header("Spawn & Movement Settings")]
    [SerializeField] private float minSpawnInterval = 0.65f;
    [SerializeField] private float maxSpawnInterval = 1.05f;
    [SerializeField] private float minFallSpeed = 240f;
    [SerializeField] private float maxFallSpeed = 380f;
    [Range(0f, 1f)]
    [SerializeField] private float angryItemChance = 0.35f;

    [Header("Item Appearance (Zero Art Assets Needed)")]
    [SerializeField] private Vector2 itemSize = new Vector2(180f, 180f);
    [SerializeField] private float horizontalPadding = 110f;
    [SerializeField] private Color goodItemColor = new Color(0.18f, 0.80f, 0.44f, 1f);  // Fresh Green
    [SerializeField] private Color angryItemColor = new Color(0.91f, 0.30f, 0.24f, 1f); // Angry Red
    [Tooltip("Optional custom sprite for good groceries. Leave empty for clean built-in shapes.")]
    [SerializeField] private Sprite goodItemSprite;
    [Tooltip("Optional custom sprite for angry groceries. Leave empty for clean built-in shapes.")]
    [SerializeField] private Sprite angryItemSprite;

    [Header("Floating Feedback")]
    [SerializeField] private bool enableFloatingPopups = true;

    private static readonly string[] GoodLabels =
    {
        "APPLE\n+10",
        "MILK\n+10",
        "BREAD\n+10",
        "CHEESE\n+10",
        "BANANA\n+10"
    };

    private static readonly string[] AngryLabels =
    {
        "ROTTEN\nTOMATO",
        "ANGRY\nCART",
        "EXPIRED\nMILK",
        "EVIL\nCAN",
        "MAD\nCART"
    };

    private readonly List<GroceryItem> activeItems = new List<GroceryItem>();
    private GameManager gameManager;
    private bool isSpawning;
    private float nextSpawnTimer;

    private void Awake()
    {
        if (playArea == null)
            playArea = GetComponent<RectTransform>();
    }

    private void Update()
    {
        if (!isSpawning || gameManager == null || !gameManager.IsPlaying)
            return;

        nextSpawnTimer -= Time.deltaTime;
        if (nextSpawnTimer <= 0f)
        {
            SpawnGrocery();
            nextSpawnTimer = Random.Range(minSpawnInterval, maxSpawnInterval);
        }
    }

    /// <summary>
    /// Starts spawning groceries for a new game session.
    /// </summary>
    public void BeginSpawning(GameManager manager)
    {
        gameManager = manager;
        isSpawning = true;
        nextSpawnTimer = 0.35f; // Quick first spawn after layout initializes
    }

    /// <summary>
    /// Enables or pauses spawning without destroying currently visible items.
    /// </summary>
    public void SetSpawningActive(bool active)
    {
        isSpawning = active;
    }

    /// <summary>
    /// Stops spawning and destroys all remaining groceries (called on Win / Game Over).
    /// </summary>
    public void StopAndClear()
    {
        isSpawning = false;

        for (int i = activeItems.Count - 1; i >= 0; i--)
        {
            if (activeItems[i] != null)
                Destroy(activeItems[i].gameObject);
        }

        activeItems.Clear();
    }

    public void UnregisterItem(GroceryItem item)
    {
        activeItems.Remove(item);
    }

    private void SpawnGrocery()
    {
        if (playArea == null)
        {
            Debug.LogWarning("[GrocerySpawner] PlayArea RectTransform is missing!");
            return;
        }

        Rect area = playArea.rect;
        if (area.width <= 1f || area.height <= 1f)
            return; // Wait until Canvas layout has resolved

        bool isAngry = Random.value < angryItemChance;

        // Calculate safe horizontal spawn range inside PlayArea
        float halfItemW = itemSize.x * 0.5f;
        float pad = Mathf.Max(horizontalPadding, halfItemW + 16f);
        float minX = area.xMin + pad;
        float maxX = area.xMax - pad;
        float spawnX = (minX < maxX) ? Random.Range(minX, maxX) : area.center.x;

        float spawnY = area.yMax + itemSize.y * 0.6f;
        float despawnY = area.yMin - itemSize.y * 0.6f;

        // Build self-contained UI grocery item
        GameObject itemObj = new GameObject(isAngry ? "AngryGrocery" : "GoodGrocery", typeof(RectTransform));
        itemObj.transform.SetParent(playArea, false);

        RectTransform rect = itemObj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = itemSize;
        rect.localPosition = new Vector3(spawnX, spawnY, 0f);
        rect.localScale = Vector3.one;

        // Visual card using built-in Unity UI Image (no external art required)
        Image bgImage = itemObj.AddComponent<Image>();
        bgImage.color = isAngry ? angryItemColor : goodItemColor;
        bgImage.raycastTarget = true;

        Sprite chosenSprite = isAngry ? angryItemSprite : goodItemSprite;
        if (chosenSprite != null)
        {
            bgImage.sprite = chosenSprite;
            bgImage.preserveAspect = true;
        }

        // Crisp border using built-in Unity UI Outline
        Outline outline = itemObj.AddComponent<Outline>();
        outline.effectColor = isAngry
            ? new Color(0.45f, 0.05f, 0.05f, 0.9f)
            : new Color(0.05f, 0.35f, 0.15f, 0.9f);
        outline.effectDistance = new Vector2(5f, -5f);

        CanvasGroup canvasGroup = itemObj.AddComponent<CanvasGroup>();
        canvasGroup.alpha = 1f;

        // Centered bold TMP label so item type is immediately readable
        GameObject labelObj = new GameObject("Label", typeof(RectTransform));
        labelObj.transform.SetParent(itemObj.transform, false);

        RectTransform labelRect = labelObj.GetComponent<RectTransform>();
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = new Vector2(10f, 10f);
        labelRect.offsetMax = new Vector2(-10f, -10f);

        TextMeshProUGUI label = labelObj.AddComponent<TextMeshProUGUI>();
        if (label.font == null && TMP_Settings.defaultFontAsset != null)
            label.font = TMP_Settings.defaultFontAsset;

        label.text = isAngry
            ? AngryLabels[Random.Range(0, AngryLabels.Length)]
            : GoodLabels[Random.Range(0, GoodLabels.Length)];
        label.alignment = TextAlignmentOptions.Center;
        label.fontStyle = FontStyles.Bold;
        label.color = Color.white;
        label.enableAutoSizing = true;
        label.fontSizeMin = 20f;
        label.fontSizeMax = 34f;
        label.raycastTarget = false;

        // Attach interactive GroceryItem behaviour
        GroceryItem item = itemObj.AddComponent<GroceryItem>();
        float fallSpeed = Random.Range(minFallSpeed, maxFallSpeed);
        item.Initialize(gameManager, this, bgImage, canvasGroup, isAngry, fallSpeed, despawnY);

        activeItems.Add(item);
    }

    /// <summary>
    /// Spawns a brief floating "+10" or "-1 LIFE!" popup where the player tapped.
    /// </summary>
    public void SpawnFloatingPopup(Vector3 localPosition, string text, Color color)
    {
        if (!enableFloatingPopups || playArea == null)
            return;

        GameObject popupObj = new GameObject("ScorePopup", typeof(RectTransform));
        popupObj.transform.SetParent(playArea, false);

        RectTransform rect = popupObj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(240f, 70f);
        rect.localPosition = localPosition;

        CanvasGroup cg = popupObj.AddComponent<CanvasGroup>();
        cg.alpha = 1f;
        cg.blocksRaycasts = false;
        cg.interactable = false;

        TextMeshProUGUI tmp = popupObj.AddComponent<TextMeshProUGUI>();
        if (tmp.font == null && TMP_Settings.defaultFontAsset != null)
            tmp.font = TMP_Settings.defaultFontAsset;

        tmp.text = text;
        tmp.color = color;
        tmp.fontSize = 44f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;

        // Playful upward drift + fade out (unscaled so the final winning/losing popup still fades cleanly)
        Sequence seq = DOTween.Sequence().SetUpdate(true);
        seq.Append(rect.DOLocalMoveY(localPosition.y + 90f, 0.55f).SetEase(Ease.OutCubic));
        seq.Join(cg.DOFade(0f, 0.55f).SetEase(Ease.InQuad));
        seq.OnComplete(() =>
        {
            if (popupObj != null)
                Destroy(popupObj);
        });
    }
}
