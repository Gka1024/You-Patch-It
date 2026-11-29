using UnityEngine;
using UnityEngine.UI;

public class TaskbarIcon : MonoBehaviour
{
    [SerializeField] private AppType appType;
    public AppType AppType => appType;

    [SerializeField] private Button button;

    public void Initialize(AppType type)
    {
        appType = type;
    }

    void Awake()
    {
        button.onClick.AddListener(Open);
    }

    private void Open()
    {
        UIManager_Temp.Instance.ToggleFocus(appType);
    }

}