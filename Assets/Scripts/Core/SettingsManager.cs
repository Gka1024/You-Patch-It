using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance;

    private const string SETTINGS_KEY = "GameSettings";

    public GameSettings Settings { get; private set; }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadSettings();
    }

    private void Start()
    {
        ApplySettings();
    }

    private void OnApplicationQuit()
    {
        SaveSettings();
    }

    private void LoadSettings()
    {
        Settings = new GameSettings();

        if (!PlayerPrefs.HasKey(SETTINGS_KEY))
        {
            Settings.display.resolutionWidth = Screen.width;
            Settings.display.resolutionHeight = Screen.height;
            return;
        }

        string json = PlayerPrefs.GetString(SETTINGS_KEY);
        JsonUtility.FromJsonOverwrite(json, Settings);
    }

    public void SaveSettings()
    {
        string json = JsonUtility.ToJson(Settings);

        PlayerPrefs.SetString(SETTINGS_KEY, json);
        PlayerPrefs.Save();

        Debug.Log("설정 저장 완료");
    }

    public void ApplySettings()
    {
        AudioManager.Instance?.ApplySettings(Settings.audio);
    }

    public void ResetSettings()
    {
        Settings = new GameSettings();

        Settings.display.resolutionWidth = Screen.width;
        Settings.display.resolutionHeight = Screen.height;

        ApplySettings();
        SaveSettings();
    }

    // ==== SoundSettings

    public void SetMasterVolume(float volume)
    {
        Settings.audio.masterVolume = volume;
        AudioManager.Instance?.SetMasterVolume(volume);
    }

    public void SetBGMVolume(float volume)
    {
        Settings.audio.bgmVolume = volume;
        AudioManager.Instance?.SetBGMVolume(volume);
    }

    public void SetSFXVolume(float volume)
    {
        Settings.audio.sfxVolume = volume;
        AudioManager.Instance?.SetSFXVolume(volume);
    }

    public void SetUIVolume(float volume)
    {
        Settings.audio.uiVolume = volume;
        AudioManager.Instance?.SetUIVolume(volume);
    }

    public void SetMuted(bool muted)
    {
        Settings.audio.isMuted = muted;
        AudioManager.Instance?.SetMuted(muted);
    }

    // ==== UISettings

    public void SetShowTooltip(bool value)
    {
        Settings.ui.showTooltip = value;
    }

    public void SetShowConfirmPopup(bool value)
    {
        Settings.ui.showConfirmPopup = value;
    }

    public void SetShowSeasonReport(bool value)
    {
        Settings.ui.showSeasonReport = value;
    }

    public void SetShowMailAlarm(bool value)
    {
        Settings.ui.showMailAlarm = value;
    }

    public void SetEnableEscClose(bool value)
    {
        Settings.ui.enableEscClose = value;
    }

    // ==== Save


}