
using UnityEngine;
using UnityEngine.EventSystems;

public enum ResizeDirection
{
    Left,
    Right,
    Bottom
}

public class DesktopWindowResizeHandle : MonoBehaviour, IPointerDownHandler, IDragHandler
{
    [Header("References")]
    [SerializeField] private RectTransform window;
    [SerializeField] private ApplicationWindow applicationWindow;

    [Header("Resize")]
    [SerializeField] private ResizeDirection direction;
    [SerializeField] private Vector2 minSize = new Vector2(300f, 200f);

    private Vector2 startPointerPosition;
    private Vector2 startSize;
    private Vector2 startPosition;

    public void OnPointerDown(PointerEventData eventData)
    {
        startPointerPosition = eventData.position;
        startSize = window.sizeDelta;
        startPosition = window.anchoredPosition;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            window,
            startPointerPosition,
            eventData.pressEventCamera,
            out Vector2 startLocalPosition))
            return;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            window,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 currentLocalPosition))
            return;

        Vector2 delta = currentLocalPosition - startLocalPosition;

        Vector2 newSize = startSize;
        Vector2 newPosition = startPosition;

        float sizeDelta = 0f;

        switch (direction)
        {
            case ResizeDirection.Left:
                sizeDelta = -delta.x;
                newSize.x = Mathf.Max(minSize.x, startSize.x + sizeDelta);
                newPosition.x -= (newSize.x - startSize.x) * 0.5f;
                break;

            case ResizeDirection.Right:
                sizeDelta = delta.x;
                newSize.x = Mathf.Max(minSize.x, startSize.x + sizeDelta);
                newPosition.x += (newSize.x - startSize.x) * 0.5f;
                break;

            case ResizeDirection.Bottom:
                sizeDelta = -delta.y;
                newSize.y = Mathf.Max(minSize.y, startSize.y + sizeDelta);
                newPosition.y -= (newSize.y - startSize.y) * 0.5f;
                break;
        }

        window.sizeDelta = newSize;
        window.anchoredPosition = newPosition;
        applicationWindow.ResizeComponents(window);
    }
}
