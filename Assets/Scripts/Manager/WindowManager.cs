using System.Collections.Generic;
using UnityEngine;

public class UIManager_Temp : MonoBehaviour
{
    public static UIManager_Temp Instance;

    [SerializeField] private List<ApplicationWindow> applications;
    [SerializeField] private List<TaskbarIcon> taskbarIcons;
    private Dictionary<AppType, ApplicationWindow> applicationDictionary = new();

    private ApplicationWindow focusWindow;

    void Awake()
    {
        Instance = this;
        RegisterApplicationDictionary();
    }

    private void RegisterApplicationDictionary()
    {
        foreach (ApplicationWindow app in applications)
        {
            applicationDictionary.Add(app.appType, app);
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

    public void MinimizeApplication()
    {

    }

    public void ToggleFocus(AppType type)
    {
        if (focusWindow == null || focusWindow.appType != type)
        {
            OpenApplication(type);
        }
        else
        {
            focusWindow.Minimize();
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