
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class UIImageFullScreen : MonoBehaviour
{
    private RectTransform rectTransform;
    private RectTransform parentRect;
    private Image image;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        parentRect = transform.parent as RectTransform;
        image = GetComponent<Image>();
    }

    private void Start()
    {
        UpdateFullScreen();
    }

    private void Update()
    {
        UpdateFullScreen();
    }

    private void UpdateFullScreen()
    {
        if (parentRect == null || image.sprite == null)
            return;

        float parentWidth = parentRect.rect.width;
        float parentHeight = parentRect.rect.height;

        float imageWidth = image.sprite.rect.width;
        float imageHeight = image.sprite.rect.height;

        float aspectRatio = imageWidth / imageHeight;

        float targetWidth = Mathf.Max(
            parentWidth,
            parentHeight * aspectRatio
        );

        float targetHeight = targetWidth / aspectRatio;

        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);

        rectTransform.anchoredPosition = Vector2.zero;
        rectTransform.sizeDelta = new Vector2(targetWidth, targetHeight);
    }
}
