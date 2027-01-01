using UnityEngine;
using UnityEngine.UI;

public class GeneralSettingsUI : MonoBehaviour
{
    [Header("UI Settings")]
    [SerializeField] private Toggle tooltipToggle;
    [SerializeField] private Toggle confirmPopupToggle;
    [SerializeField] private Toggle seasonReportToggle;
    [SerializeField] private Toggle mailAlarmToggle;

    private SettingsManager settingsManager;

    private void Start()
    {
        settingsManager = SettingsManager.Instance;

        Initialize();
        AddListeners();
    }

    private void Initialize()
    {
        GameSettings.UISettings settings = settingsManager.Settings.ui;

        tooltipToggle.SetIsOnWithoutNotify(settings.showTooltip);
        confirmPopupToggle.SetIsOnWithoutNotify(settings.showConfirmPopup);
        seasonReportToggle.SetIsOnWithoutNotify(settings.showSeasonReport);
        mailAlarmToggle.SetIsOnWithoutNotify(settings.showMailAlarm);
    }

    private void AddListeners()
    {
        tooltipToggle.onValueChanged.AddListener(settingsManager.SetShowTooltip);
        confirmPopupToggle.onValueChanged.AddListener(settingsManager.SetShowConfirmPopup);
        seasonReportToggle.onValueChanged.AddListener(settingsManager.SetShowSeasonReport);
        mailAlarmToggle.onValueChanged.AddListener(settingsManager.SetShowMailAlarm);
    }
}