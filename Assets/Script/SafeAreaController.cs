
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class SafeAreaController : MonoBehaviour
{
    private RectTransform rectTransform;
    private RectTransform parentRect;
    private Canvas canvas;

    private Rect lastSafeArea;
    private Vector2Int lastScreenSize;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        parentRect = transform.parent as RectTransform;
        canvas = GetComponentInParent<Canvas>();

        ApplySafeArea();
    }

    private void Update()
    {
        if (lastSafeArea != Screen.safeArea ||
            lastScreenSize.x != Screen.width ||
            lastScreenSize.y != Screen.height)
        {
            ApplySafeArea();
        }
    }

    private void ApplySafeArea()
    {
        if (parentRect == null || canvas == null)
            return;

        Rect safeArea = Screen.safeArea;

        Camera cam = canvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null
            : canvas.worldCamera;

        Vector2 min;
        Vector2 max;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect, safeArea.min, cam, out min);

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect, safeArea.max, cam, out max);

        Rect parentBounds = parentRect.rect;

        rectTransform.anchorMin = new Vector2(
            (min.x - parentBounds.xMin) / parentBounds.width,
            (min.y - parentBounds.yMin) / parentBounds.height);

        rectTransform.anchorMax = new Vector2(
            (max.x - parentBounds.xMin) / parentBounds.width,
            (max.y - parentBounds.yMin) / parentBounds.height);

        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;

        lastSafeArea = safeArea;
        lastScreenSize = new Vector2Int(Screen.width, Screen.height);
    }
}
