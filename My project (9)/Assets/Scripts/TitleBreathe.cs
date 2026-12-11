using UnityEngine;
using DG.Tweening;

public class TitleBreathe : MonoBehaviour
{
    [SerializeField] private float scaleMultiplier = 1.06f;
    [SerializeField] private float duration = 1.5f;

    private void Start()
    {
        transform.DOScale(Vector3.one * scaleMultiplier, duration)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }
}