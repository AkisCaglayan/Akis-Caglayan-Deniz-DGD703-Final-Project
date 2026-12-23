using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class ButtonPunch : MonoBehaviour
{
    [SerializeField] private float punchScale = 0.15f;
    [SerializeField] private float duration = 0.25f;

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
        if (button != null)
            button.onClick.AddListener(PlayPunch);
    }

    private void PlayPunch()
    {
        transform.DOKill(true);
        transform.DOPunchScale(Vector3.one * punchScale, duration, 6, 0.5f).SetUpdate(true);
    }

    private void OnDestroy()
    {
        transform.DOKill();
    }
}
