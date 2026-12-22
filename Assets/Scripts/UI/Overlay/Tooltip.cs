
using TMPro;
using UnityEngine;

public class Tooltip : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text tooltipText;
    [SerializeField] private RectTransform targetRect;

    [Header("Size")]
    [SerializeField] private Vector2 padding = new Vector2(16f, 10f);
    [SerializeField] private float maxContentWidth = 320f;
    [SerializeField] private float verticalSpacing = 5f;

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
        // 텍스트의 자연스러운 너비 측정
        Vector2 titleSize = titleText.GetPreferredValues();
        Vector2 descSize = tooltipText.GetPreferredValues();

        // 최대 너비 제한
        float contentWidth = Mathf.Min(
            Mathf.Max(titleSize.x, descSize.x),
            maxContentWidth
        );

        // 텍스트 너비를 부모 너비에 맞춤
        float finalWidth = contentWidth + padding.x;

        // 변경된 너비를 기준으로 실제 텍스트 높이 계산
        Vector2 finalTitleSize = titleText.GetPreferredValues(finalWidth, 0f);
        Vector2 finalDescSize = tooltipText.GetPreferredValues(finalWidth, 0f);

        // 최종 툴팁 크기
        float finalHeight = finalTitleSize.y
                          + finalDescSize.y
                          + verticalSpacing
                          + padding.y;

        targetRect.sizeDelta = new Vector2(finalWidth, finalHeight);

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
