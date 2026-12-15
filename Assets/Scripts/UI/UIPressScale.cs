
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using UnityEngine.UI;

public class UIPressScale : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerDownHandler,
    IPointerUpHandler
{
    [Header("Scale Settings")]
    [SerializeField] private float hoverScale = 1.05f;
    [SerializeField] private float pressScale = 1.08f;
    [SerializeField] private float animationSpeed = 15f;

    [Header("Text Color Settings")]
    [SerializeField] private bool changeTextColor = true;
    [SerializeField] private TMP_Text tmpText;
    [SerializeField] private Color hoverTextColor = Color.yellow;
    [SerializeField] private float colorTransitionSpeed = 15f;

    private Vector3 originalScale;
    private Vector3 targetScale;

    private Color originalTextColor;
    private Color targetTextColor;

    private bool isHovered;
    private bool isPressed;

    private void Awake()
    {
        originalScale = transform.localScale;
        targetScale = originalScale;

        if (tmpText != null)
            originalTextColor = tmpText.color;

        targetTextColor = originalTextColor;
    }

    private void Update()
    {
        // Scale animation
        if (isPressed)
            targetScale = originalScale * pressScale;
        else if (isHovered)
            targetScale = originalScale * hoverScale;
        else
            targetScale = originalScale;

        transform.localScale = Vector3.Lerp(
            transform.localScale,
            targetScale,
            Time.unscaledDeltaTime * animationSpeed
        );

        // Text color animation
        if (changeTextColor)
        {
            targetTextColor = isHovered
                ? hoverTextColor
                : originalTextColor;

            if (tmpText != null)
            {
                tmpText.color = Color.Lerp(
                    tmpText.color,
                    targetTextColor,
                    Time.unscaledDeltaTime * colorTransitionSpeed
                );
            }
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        isPressed = false;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isPressed = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isPressed = false;
    }

    private void OnDisable()
    {
        isHovered = false;
        isPressed = false;

        transform.localScale = originalScale;

        if (tmpText != null)
            tmpText.color = originalTextColor;
    }
}
