using UnityEngine;
using UnityEngine.UI;

public class TitleUI : MonoBehaviour
{
    public Button StartButton;
    public Button LoadButton;
    public Button SettingsButton;
    public Button QuitButton;

    public GameObject LoadObject;
    public GameObject SettingsObject;
    public GameObject QuitObject;

    void Awake()
    {
        StartButton.onClick.AddListener(StartGame);
        LoadButton.onClick.AddListener(ShowLoad);
        SettingsButton.onClick.AddListener(ShowSettings);
        QuitButton.onClick.AddListener(ShowQuit);
    }

    private void StartGame()
    {
        Debug.Log("!@#");
        GameManager.Instance.PlayGame();
        gameObject.SetActive(false);
    }

    private void ShowLoad()
    {
        LoadObject.SetActive(true);
    }

    private void ShowSettings()
    {
        SettingsObject.SetActive(true);
    }

    private void ShowQuit()
    {
        QuitObject.SetActive(true);
    }
}
