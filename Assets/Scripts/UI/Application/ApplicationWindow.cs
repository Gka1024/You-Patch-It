using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 공통 창 프레임(DesktopWindow 프리팹)의 동작: 타이틀/아이콘 설정, 닫기, 포커스(활성/비활성 타이틀바 색).
/// 앱 콘텐츠는 프리팹의 Content 아래에 넣는다.
/// </summary>
public class ApplicationWindow : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private RectTransform titlebar;
    [SerializeField] private Image titleBarImage;
    [SerializeField] private Image windowImage;
    [SerializeField] private RectTransform windowEdge;

    [SerializeField] private Image iconImage;
    [SerializeField] private Sprite activeSprite;
    [SerializeField] private Sprite inactiveSprite;

    [SerializeField] private UnityEvent onClosed;

    [SerializeField] private Button minimizeButton;
    [SerializeField] private Button maximizeButton;
    [SerializeField] private Button closeButton;

    public bool IsFocused { get; private set; }
    public bool IsMinimized { get; private set; }
    public bool IsMaximized { get; private set; }

    private Vector2 originalPosition;
    private Vector2 originalSize;

    public AppType appType;

    private void Awake()
    {
        minimizeButton.onClick.AddListener(Minimize);
        maximizeButton.onClick.AddListener(MaximizeToggle);
        closeButton.onClick.AddListener(Close);
    }

    private void OnEnable()
    {
        Focus();
    }

    private void OnDisable()
    {

    }

    public void SetTitle(string title)
    {
        if (titleText != null)
            titleText.text = title;
    }

    public void SetIcon(Sprite icon)
    {
        if (iconImage == null)
            return;

        iconImage.sprite = icon;
        iconImage.enabled = icon != null;
    }

    public void Focus()
    {
        IsFocused = true;
        IsMinimized = false;

        SetFocused(true);

        transform.SetAsLastSibling();
        UIManager_Temp.Instance.FocusWindow(this);
    }

    public void Unfocus()
    {
        IsFocused = false;
        SetFocused(false);
    }

    public void SetFocused(bool value)
    {
        if (titleBarImage == null)
            return;

        Sprite sprite = value ? activeSprite : inactiveSprite;

        if (sprite != null)
            titleBarImage.sprite = sprite;
    }

    public void Minimize()
    {
        UIManager_Temp.Instance.ToggleFocus(appType);
    }

    public void MaximizeToggle()
    {
        if (IsMaximized)
        {
            IsMaximized = false;
            Restore();
        }
        else
        {
            IsMaximized = true;
            Maximize();
        }
    }

    private void Restore()
    {
        RectTransform rect = GetComponent<RectTransform>();

        rect.anchoredPosition = originalPosition;
        rect.sizeDelta = originalSize;

        ResizeComponents(rect);
    }

    private void Maximize()
    {
        RectTransform rect = GetComponent<RectTransform>();

        originalPosition = rect.anchoredPosition;
        originalSize = rect.sizeDelta;

        rect.anchoredPosition = new Vector2(0, 10f);
        rect.sizeDelta = new Vector2(640, 340);
        ResizeComponents(rect);
    }

    public void ResizeComponents(RectTransform rect)
    {
        titlebar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, rect.sizeDelta.x);
        titleBarImage.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, rect.sizeDelta.x);
        windowImage.rectTransform.sizeDelta = rect.sizeDelta;
        windowEdge.sizeDelta = rect.sizeDelta;
    }

    public void Close()
    {
        gameObject.SetActive(false);
        UIManager_Temp.Instance.RemoveTaskbarIcon(appType);
        onClosed.Invoke();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        Focus();
    }
}
