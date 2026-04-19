using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class MenuButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image buttonImage;
    [SerializeField] private TextMeshProUGUI buttonText;
    [SerializeField] private Outline buttonOutline;

    [Header("Colors")]
    [SerializeField] private Color normalButtonColor = new Color32(5, 5, 5, 255);
    [SerializeField] private Color hoverButtonColor = new Color32(20, 20, 20, 255);

    [SerializeField] private Color normalTextColor = new Color32(255, 220, 220, 255);
    [SerializeField] private Color hoverTextColor = new Color32(255, 255, 255, 255);

    [Header("Outline")]
    [SerializeField] private Color outlineColor = new Color32(255, 42, 42, 0);
    [SerializeField] private float hoverOutlineAlpha = 0.4f;
    [SerializeField] private float outlineFadeSpeed = 8f;

    [Header("Scale")]
    [SerializeField] private Vector3 normalScale = new Vector3(1f, 1f, 1f);
    [SerializeField] private Vector3 hoverScale = new Vector3(1.05f, 1.05f, 1f);

    [Header("Animation")]
    [SerializeField] private float scaleSpeed = 8f;

    private Vector3 targetScale;
    private float targetOutlineAlpha;

    private void Reset()
    {
        buttonImage = GetComponent<Image>();
        buttonText = GetComponentInChildren<TextMeshProUGUI>();
        buttonOutline = GetComponent<Outline>();
    }

    private void Start()
    {
        targetScale = normalScale;
        transform.localScale = normalScale;

        if (buttonImage != null)
        {
            buttonImage.color = normalButtonColor;
        }

        if (buttonText != null)
        {
            buttonText.color = normalTextColor;
        }

        if (buttonOutline != null)
        {
            Color c = outlineColor;
            c.a = 0f;
            buttonOutline.effectColor = c;
        }
    }

    private void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.deltaTime * scaleSpeed);

        if (buttonOutline != null)
        {
            Color c = buttonOutline.effectColor;
            c.r = outlineColor.r;
            c.g = outlineColor.g;
            c.b = outlineColor.b;
            c.a = Mathf.Lerp(c.a, targetOutlineAlpha, Time.deltaTime * outlineFadeSpeed);
            buttonOutline.effectColor = c;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (buttonImage != null)
        {
            buttonImage.color = hoverButtonColor;
        }

        if (buttonText != null)
        {
            buttonText.color = hoverTextColor;
        }

        targetScale = hoverScale;
        targetOutlineAlpha = hoverOutlineAlpha;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (buttonImage != null)
        {
            buttonImage.color = normalButtonColor;
        }

        if (buttonText != null)
        {
            buttonText.color = normalTextColor;
        }

        targetScale = normalScale;
        targetOutlineAlpha = 0f;
    }
}