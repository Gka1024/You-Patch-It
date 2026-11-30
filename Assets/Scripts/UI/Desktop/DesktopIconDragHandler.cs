
using UnityEngine;
using UnityEngine.EventSystems;

public class DesktopIconDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("References")]
    [SerializeField] private RectTransform iconRect;
    [SerializeField] private RectTransform desktopRect;
    [SerializeField] private DesktopIconGrid gridManager;

    public RectTransform RectTransform => iconRect;
    public int Column { get; private set; } = -1;
    public int Row { get; private set; } = -1;

    private Vector2 dragOffset;

    private void Awake()
    {
        if (iconRect == null)
            iconRect = GetComponent<RectTransform>();
    }

    private void OnEnable()
    {
        gridManager.RegisterIcon(this);
    }

    private void OnDisable()
    {
        if (gridManager != null)
            gridManager.UnregisterIcon(this);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        gameObject.transform.SetAsLastSibling();

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            desktopRect,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPosition
        );

        dragOffset = iconRect.anchoredPosition - localPosition;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
            desktopRect,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPosition))
            return;

        iconRect.anchoredPosition = localPosition + dragOffset;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        gridManager.SnapIcon(this, iconRect.anchoredPosition);
    }

    public void SetGridPosition(int column, int row)
    {
        Column = column;
        Row = row;

        iconRect.anchoredPosition =
            gridManager.GetGridPosition(column, row);
    }
}
