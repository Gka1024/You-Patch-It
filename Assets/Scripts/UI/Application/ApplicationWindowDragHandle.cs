using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 타이틀바에 붙여 창을 드래그로 옮긴다. 위치는 항상 정수 픽셀로 스냅된다.
/// </summary>
public class ApplicationWindowDragHandle : MonoBehaviour, IBeginDragHandler, IDragHandler, IPointerDownHandler
{
    [SerializeField] private RectTransform window;
    [SerializeField] private ApplicationWindow DesktopWindow;
    [SerializeField] private float visibleMargin = 5f;

    private Canvas rootCanvas;
    private Vector2 rawPosition;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (DesktopWindow != null)
            DesktopWindow.Focus();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        rootCanvas = canvas != null ? canvas.rootCanvas : null;
        rawPosition = window.anchoredPosition;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (window == null || rootCanvas == null)
            return;

        // 화면 픽셀 → 캔버스 유닛. 소수점 이동량은 rawPosition 에 누적하고 표시 위치만 반올림한다.
        rawPosition += eventData.delta / rootCanvas.scaleFactor;
        window.anchoredPosition = new Vector2(Mathf.Round(rawPosition.x), Mathf.Round(rawPosition.y));
        ClampWindowPosition();
    }

    private void ClampWindowPosition()
    {
        RectTransform parent = window.parent as RectTransform;

        if (parent == null)
            return;

        Vector3[] corners = new Vector3[4];
        this.gameObject.GetComponent<RectTransform>().GetWorldCorners(corners);

        float minX = float.MaxValue;
        float maxX = float.MinValue;
        float minY = float.MaxValue;
        float maxY = float.MinValue;

        foreach (Vector3 corner in corners)
        {
            Vector3 localCorner = parent.InverseTransformPoint(corner);

            minX = Mathf.Min(minX, localCorner.x);
            maxX = Mathf.Max(maxX, localCorner.x);
            minY = Mathf.Min(minY, localCorner.y);
            maxY = Mathf.Max(maxY, localCorner.y);
        }

        Rect bounds = parent.rect;
        Vector2 offset = Vector2.zero;

        if (maxX < bounds.xMin + visibleMargin)
            offset.x = bounds.xMin + visibleMargin - maxX;
        else if (minX > bounds.xMax - visibleMargin)
            offset.x = bounds.xMax - visibleMargin - minX;

        if (minY < bounds.yMin)
            offset.y = bounds.yMin - minY;
        else if (maxY > bounds.yMax)
            offset.y = bounds.yMax - maxY;

        window.position += parent.TransformVector(offset);
    }
}

