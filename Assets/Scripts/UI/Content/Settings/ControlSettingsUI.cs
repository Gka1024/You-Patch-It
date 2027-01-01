using UnityEngine;
using UnityEngine.UI;

public class ControlSettingsUI : MonoBehaviour
{
    [SerializeField] private Toggle escCloseToggle;

    private SettingsManager settingsManager;

    private void Start()
    {
        settingsManager = SettingsManager.Instance;

        escCloseToggle.SetIsOnWithoutNotify(
            settingsManager.Settings.ui.enableEscClose
        );

        escCloseToggle.onValueChanged.AddListener(
            settingsManager.SetEnableEscClose
        );
    }
}