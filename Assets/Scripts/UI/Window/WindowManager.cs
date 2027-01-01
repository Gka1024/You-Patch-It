using System.Collections.Generic;
using UnityEngine;

public class WindowManager : MonoBehaviour
{
    public static WindowManager Instance;

    [SerializeField] private List<ApplicationWindow> applications;
    [SerializeField] private List<TaskbarIcon> taskbarIcons;

    private Dictionary<AppType, ApplicationWindow> applicationDictionary = new();
    private Dictionary<AppType, TaskbarIcon> taskbarIconDictionary = new();

    private ApplicationWindow focusWindow;

    private bool isRestricted = false;
    private AppType restrictType;

    public event System.Action OnWindowOpen;

    void Awake()
    {
        Instance = this;
        RegisterApplicationDictionary();
        RegisterTaskbarIconDictionary();
    }

    void Start()
    {
        InputManager.Instance.OnEscapePressed += CloseFocusedWindow;
    }


    private void RegisterApplicationDictionary()
    {
        foreach (ApplicationWindow app in applications)
        {
            applicationDictionary.Add(app.appType, app);
        }
    }

    private void RegisterTaskbarIconDictionary()
    {
        foreach (TaskbarIcon app in taskbarIcons)
        {
            taskbarIconDictionary.Add(app.AppType, app);
        }
    }

    public void OpenApplication(AppType appType)
    {
        if (!isRestricted || restrictType == appType)
        {
            OpenWindow(appType);
            OpenTaskBarButton(appType);
            isRestricted = false;
            OnWindowOpen?.Invoke();
        }

    }

    private void OpenWindow(AppType appType)
    {
        Debug.Log("[WindowManager] OpenApplication");

        ApplicationWindow app = applicationDictionary[appType];

        if (app == null)
        {
            Debug.Log("App Null");
            return;
        }

        Debug.Log("App notNull");
        app.gameObject.SetActive(true);
        app.Focus();
    }

    private void OpenTaskBarButton(AppType appType)
    {
        TaskbarIcon icon = taskbarIconDictionary[appType];

        if (icon == null)
        {
            return;
        }

        if (!icon.gameObject.activeSelf)
        { // 새로 연다는 뜻
            icon.transform.SetAsLastSibling();
        }

        icon.gameObject.SetActive(true);
    }

    public void MinimizeApplication()
    {

    }

    public void RemoveTaskbarIcon(AppType type)
    {
        TaskbarIcon icon = taskbarIcons.Find(x => x.AppType == type);
        icon.gameObject.SetActive(false);
    }

    public void ToggleFocus(AppType type)
    {
        if (focusWindow == null || focusWindow.appType != type)
        {
            OpenWindow(type);
        }
        else
        {
            focusWindow.gameObject.SetActive(false);
            focusWindow = null;
        }
    }

    public void FocusWindow(ApplicationWindow window)
    {
        focusWindow = window;
    }

    public void CloseFocusedWindow()
    {
        if (SettingsManager.Instance.Settings.ui.enableEscClose)
        {
            focusWindow.Close();
        }
    }

    public void RestrictOpen(AppType type)
    {
        isRestricted = true;
        restrictType = type;
    }

}

public enum AppType
{
    Dummy,
    Character, // 캐릭터 성능
    Stats, // 캐릭터 스탯
    Description, // 캐릭터 설명
    DataGraph, // 성능 그래프
    Upgrade, // 업그레이드
    Goal, // 목표
    Report, // 시즌 리포트
    Mail,
    Community,
    Settings,
    Patchnote,
}