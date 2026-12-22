using UnityEngine;
using UnityEngine.EventSystems;

public class Background : MonoBehaviour,
    IPointerDownHandler,
    IDragHandler,
    IPointerUpHandler
{
    [Header("References")]
    [SerializeField] private RectTransform backgroundRect;
    [SerializeField] private GameObject dragImagePrefab;

    private GameObject currentObject;
    private RectTransform currentImage;
    private Vector2 startPosition;

    public void OnPointerDown(PointerEventData eventData)
    {
        CloseStartMenu();

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            backgroundRect,
            eventData.position,
            eventData.pressEventCamera,
            out startPosition
        );

        if(currentObject == null)
        {
            currentObject = Instantiate(dragImagePrefab, backgroundRect);
        }

        currentObject.SetActive(true);
        currentImage = currentObject.GetComponent<RectTransform>();

        currentImage.anchoredPosition = startPosition;
        currentImage.sizeDelta = Vector2.zero;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (currentImage == null)
            return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            backgroundRect,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 currentPosition
        );

        Vector2 size = currentPosition - startPosition;

        currentImage.sizeDelta = new Vector2(
            Mathf.Abs(size.x),
            Mathf.Abs(size.y)
        );

        currentImage.anchoredPosition = startPosition + size * 0.5f;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        currentObject.SetActive(false);
    }

    private void CloseStartMenu()
    {
        UIManager.Instance.startMenu.Close();
    }
}