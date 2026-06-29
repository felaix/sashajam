using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HoverScaleTween : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Image image;

    [Header("Scale")]
    [SerializeField] private float hoverScale = 1.08f;
    [SerializeField] private float duration = 0.2f;

    [Header("Color")]
    [SerializeField] private Color hoverColor = Color.white;
    [SerializeField] private Color normalColor = new Color(0.85f, 0.85f, 0.85f);

    private Vector3 originalScale;
    private Tween scaleTween;
    private Tween colorTween;

    private void Awake()
    {
        image = GetComponent<Image>();
        originalScale = transform.localScale;
        image.color = normalColor;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        scaleTween?.Kill();
        colorTween?.Kill();

        scaleTween = transform.DOScale(originalScale * hoverScale, duration)
            .SetEase(Ease.OutBack);

        colorTween = image.DOColor(hoverColor, duration);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        scaleTween?.Kill();
        colorTween?.Kill();

        scaleTween = transform.DOScale(originalScale, duration)
            .SetEase(Ease.OutQuad);

        colorTween = image.DOColor(normalColor, duration);
    }
}