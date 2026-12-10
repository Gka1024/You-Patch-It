using UnityEngine;

public class ApplicationContentScaler : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform windowArea;
    [SerializeField] private RectTransform contentUI;

    [Header("Window Size")]
    [SerializeField] private Vector2 minWindowSize = new Vector2(300f, 200f);
    [SerializeField] private Vector2 maxWindowSize = new Vector2(640f, 340f);

    [Header("Scale")]
    [SerializeField] private float minScale = 0.25f;
    [SerializeField] private float maxScale = 0.57f;

    [Header("Position")]
    [SerializeField] private Vector2 minPosition;
    [SerializeField] private Vector2 maxPosition;

    public void UpdateScale()
    {
        Vector2 currentSize = windowArea.rect.size;

        float scaleX = Mathf.InverseLerp(minWindowSize.x, maxWindowSize.x, currentSize.x);
        float scaleY = Mathf.InverseLerp(minWindowSize.y, maxWindowSize.y, currentSize.y);

        float t = Mathf.Min(scaleX, scaleY);

        float scale = Mathf.Lerp(minScale, maxScale, t);
        Vector2 position = Vector2.Lerp(minPosition, maxPosition, t);

        contentUI.localScale = Vector3.one * scale;
        contentUI.anchoredPosition = position;
    }
}