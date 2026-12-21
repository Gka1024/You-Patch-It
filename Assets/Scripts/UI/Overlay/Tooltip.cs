using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Tooltip : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text tooltipText;
    [SerializeField] private RectTransform targetRect;

    [Header("Size")]
    [SerializeField] private Vector2 padding = new Vector2(2f, 2f);

    [Header("Position")]
    [SerializeField] private Vector2 offset = new Vector2(20f, -20f);
    [SerializeField] private float screenMargin = 10f;

    private RectTransform rectTransform;
    private RectTransform canvasRectTransform;
    private Canvas rootCanvas;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        rootCanvas = GetComponentInParent<Canvas>().rootCanvas;
        canvasRectTransform = rootCanvas.GetComponent<RectTransform>();
    }

    public void Initialize(string title, string desc)
    {
        SetTitle(title);
        SetDesc(desc);
        ResizeBox();
    }

    private void SetTitle(string text)
    {
        titleText.SetText(text);
    }

    public void SetDesc(string text)
    {
        tooltipText.SetText(text);
    }

    private void ResizeBox()
    {
        titleText.ForceMeshUpdate();
        tooltipText.ForceMeshUpdate();

        Vector2 titleSize = titleText.GetRenderedValues(false);
        Vector2 descSize = tooltipText.GetRenderedValues(false);

        float width = Mathf.Max(titleSize.x, descSize.x);
        float height = titleSize.y + descSize.y;

        targetRect.sizeDelta = new Vector2(
            width + padding.x,
            height + padding.y
        );
    }

    public void SetPosition(Vector2 screenPosition)
    {
        Camera uiCamera = rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null
            : rootCanvas.worldCamera;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRectTransform,
            screenPosition,
            uiCamera,
            out Vector2 localPosition
        );

        Vector2 finalPosition = localPosition + offset;

        Vector2 popupSize = targetRect.rect.size;
        Vector2 canvasSize = canvasRectTransform.rect.size;

        float halfWidth = popupSize.x * 0.5f;
        float halfHeight = popupSize.y * 0.5f;

        float canvasLeft = -canvasSize.x * 0.5f;
        float canvasRight = canvasSize.x * 0.5f;
        float canvasBottom = -canvasSize.y * 0.5f;
        float canvasTop = canvasSize.y * 0.5f;

        // 좌우 위치 보정
        if (finalPosition.x + halfWidth > canvasRight - screenMargin)
        {
            finalPosition.x = localPosition.x - Mathf.Abs(offset.x);
        }
        else if (finalPosition.x - halfWidth < canvasLeft + screenMargin)
        {
            finalPosition.x = localPosition.x + Mathf.Abs(offset.x);
        }

        // 상하 위치 보정
        float detectionMargin = screenMargin * 3f;

        float popupTop = finalPosition.y + halfHeight;
        float popupBottom = finalPosition.y - halfHeight;

        if (popupTop + detectionMargin > canvasTop)
        {
            float overflow = popupTop - canvasTop;
            finalPosition.y -= overflow + screenMargin;
        }
        else if (popupBottom - detectionMargin < canvasBottom)
        {
            float overflow = canvasBottom - popupBottom;
            finalPosition.y += overflow + screenMargin;
        }

        rectTransform.localPosition = finalPosition;
    }
}