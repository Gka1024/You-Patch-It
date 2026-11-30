using System.Collections.Generic;
using UnityEngine;

public class UIManager_Temp : MonoBehaviour
{
    public static UIManager_Temp Instance;

    [SerializeField] private List<ApplicationWindow> applications;
    [SerializeField] private List<TaskbarIcon> taskbarIcons;

    private Dictionary<AppType, ApplicationWindow> applicationDictionary = new();
    private Dictionary<AppType, TaskbarIcon> taskbarIconDictionary = new();

    private ApplicationWindow focusWindow;

    void Awake()
    {
        Instance = this;
        RegisterApplicationDictionary();
        RegisterTaskbarIconDictionary();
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

    public void OpenTaskBarButton(AppType appType)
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
            OpenApplication(type);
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

}

public enum AppType
{
    Dummy,
    Character,
    Data,
    Upgrade,
    Goal,
    Report,
    Patch
}