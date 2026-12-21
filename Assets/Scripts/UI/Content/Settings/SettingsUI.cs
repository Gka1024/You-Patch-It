using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingsUI : MonoBehaviour
{
    [SerializeField] private Dictionary<SettingsType, GameObject> settingDictionary = new();

    [SerializeField] private Button generalButton;
    [SerializeField] private Button displayButton;
    [SerializeField] private Button audioButton;
    [SerializeField] private Button controlButton;
    [SerializeField] private Button dataButton;

    void Awake()
    {
        generalButton.onClick.AddListener(ShowGeneral);
        displayButton.onClick.AddListener(ShowDisplay);
        audioButton.onClick.AddListener(ShowAudio);
        controlButton.onClick.AddListener(ShowControl);
        dataButton.onClick.AddListener(ShowData);
    }

    private void RemoveAll()
    {
        foreach(var kvp in settingDictionary)
        {
            kvp.Value.SetActive(false);
        }
    }

    private void OnDisable()
    {
        SettingsManager.Instance.SaveSettings();
    }

    private void ShowContents(SettingsType type)
    {
        RemoveAll();
        settingDictionary[type].SetActive(true);
    }

    private void ShowGeneral()
    {
        ShowContents(SettingsType.General);
    }

    private void ShowDisplay()
    {
        ShowContents(SettingsType.Display);
    }

    private void ShowAudio()
    {
        ShowContents(SettingsType.Audio);
    }

    private void ShowControl()
    {
        ShowContents(SettingsType.Control);
    }

    private void ShowData()
    {
        ShowContents(SettingsType.Data);
    }


}

public enum SettingsType
{
    General,
    Display,
    Audio,
    Control,
    Data
}