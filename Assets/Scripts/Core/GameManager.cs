using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [SerializeField] private CharacterDatabase characterDatabase;

    [SerializeField] private RuntimeCharacterManager runtimeCharacterManager;
    [SerializeField] private ResourceManager resourceManager;
    [SerializeField] private StatisticsManager statisticsManager;
    [SerializeField] private ResultManager resultManager;

    private void Awake()
    {
        Instance = this;

        characterDatabase.Initialize();
        statisticsManager.Initialize(characterDatabase);
        resultManager.Initialize(characterDatabase);

        Application.runInBackground = true;
        Application.targetFrameRate = 60;
    }

    private IEnumerator Start()
    {
        runtimeCharacterManager.Initialize(characterDatabase);
        resourceManager.SetStartResource(50f, 300, 1000);
        SeasonManager.Instance.StartSeason();
        SaveManager.Instance.RefreshSaveList();

        yield return null;
    }

    public void PlayGame()
    {
        PrologueManager.Instance.StartPrologue();
    }

    void OnApplicationFocus(bool focus)
    {
        Application.targetFrameRate = focus ? 60 : 15;
    }

    public void GameOver()
    {
        UIManager.Instance.SetGameOverMenu(true);
    }
}