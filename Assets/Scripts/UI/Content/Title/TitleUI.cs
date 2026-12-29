using UnityEngine;
using UnityEngine.UI;

public class TitleUI : MonoBehaviour
{
    public Button StartButton;
    public Button LoadButton;
    public Button SettingsButton;
    public Button QuitButton;

    public GameObject InstructionObject;
    public GameObject ResolutionSetting;

    void Awake()
    {
        StartButton.onClick.AddListener(StartGame);
    }

    private void StartGame()
    {
        Debug.Log("!@#");
        GameManager.Instance.PlayGame();
        gameObject.SetActive(false);
    }

    private void ShowInstruction()
    {
        InstructionObject.SetActive(true);
    }

    private void ShowResolutionSetting()
    {
        ResolutionSetting.SetActive(true);
    }
}
