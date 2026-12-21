using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum SeasonState
{
    None,
    Start,
    Patch,
    GeneratePlayer,
    Pick,
    Simulation,
    Result,
    Trust,
    Reward,
    End
}

public class SeasonManager : MonoBehaviour
{
    public static SeasonManager Instance { get; private set; }

    private int SubSeasonCount = 3;
    private const int ADDITIONAL_SUBSEASON = 3051;

    public int CurrentSeason { get; private set; } = 1;
    public int CurrentSubSeason { get; private set; } = 1;
    public SeasonState CurrentState { get; private set; }

    public int DisplaySeason { get; private set; } = 1;
    public int DisplaySubSeason { get; private set; } = 1;

    public int SeasonSeed { get; private set; }
    private System.Random seasonRandom;

    private bool isSeasonFinished;
    public bool IsSeasonFinished => isSeasonFinished;

    public event System.Action OnSeasonEnd;

    private List<RuntimePlayer> players = new();
    private List<MatchData> matches = new();
    private List<BattleResult> results = new();

    [Header("Simulation Loading")]
    [SerializeField] private GameObject simulationLoadingPanel;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        UnlockManager.Instance.OnUnlockChanged += IsSubSeasonChaged;
        //StartCoroutine(StartOnLoad());
    }

    private IEnumerator StartOnLoad()
    {
        StartSeason();

        yield return 0;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public int NextSeed()
    {
        return seasonRandom.Next();
    }

    private void IsSubSeasonChaged()
    {
        if (UnlockManager.Instance.IsUnlocked(ADDITIONAL_SUBSEASON))
        {
            Debug.Log("!@#");

            SubSeasonCount = 4;
            UnlockManager.Instance.OnUnlockChanged -= IsSubSeasonChaged;
        }
    }

    //====================================================
    // Season Flow
    //====================================================

    public void StartSeason()
    {
        CurrentSubSeason = 1;
        ChangeState(SeasonState.Start);
    }

    private void StartSubSeason()
    {
        SeasonSeed = UnityEngine.Random.Range(0, int.MaxValue);
        seasonRandom = new System.Random(SeasonSeed);

        Debug.Log($"Season : {CurrentSeason}-{CurrentSubSeason} || Seed : {SeasonSeed}");

        ChangeState(SeasonState.Patch);
    }

    private void NextSubSeason()
    {
        CurrentSubSeason++;

        if (CurrentSubSeason > SubSeasonCount)
        {
            ChangeState(SeasonState.Trust);
            return;
        }

        StartSubSeason();
    }

    public void NextSeason()
    {
        if (!isSeasonFinished)
            return;

        isSeasonFinished = false;
        CurrentSeason++;
        CurrentSubSeason = 1;

        StartSeason();
    }

    public void CheckSeasonFinished()
    {
        if (!isSeasonFinished)
            return;

        NextSeason();
        //UIManager.Instance.dashBoardUI.SetSeasonFinish(false);
    }

    //====================================================
    // State Finish
    //====================================================

    public void FinishStart()
    {
        StartSubSeason();
    }

    public void FinishPatch()
    {
        DisplaySeason = CurrentSeason;
        DisplaySubSeason = CurrentSubSeason;

        UIManager.Instance.RefreshStartMenu();

        ChangeState(SeasonState.GeneratePlayer);
    }

    public void FinishGeneratePlayer()
    {
        ChangeState(SeasonState.Pick);
    }

    public void FinishPick()
    {
        ChangeState(SeasonState.Simulation);
    }

    public void FinishSimulation()
    {
        ChangeState(SeasonState.Result);
    }

    public void FinishResult()
    {
        NextSubSeason();
    }

    public void FinishTrust()
    {
        ChangeState(SeasonState.Reward);
    }

    public void FinishReward()
    {
        ChangeState(SeasonState.End);
    }

    //====================================================
    // State Machine
    //====================================================

    private void ChangeState(SeasonState state)
    {
        CurrentState = state;

        Debug.Log($"State : {state}");

        switch (state)
        {
            case SeasonState.Start:
                GoalManager.Instance.SeasonReset();
                FinishStart();
                break;

            case SeasonState.Patch:
                //   UIManager.Instance.dashBoardUI.ShowCharacter();
                UIManager.Instance.RefreshStartMenu();
                PatchManager.Instance.StartPatch();
                break;

            case SeasonState.GeneratePlayer:
                GeneratePlayersForCurrentSubSeason();
                FinishGeneratePlayer();
                break;

            case SeasonState.Pick:
                PickManager.Instance.GetCharacterPreferenceDebug();
                matches = PickManager.Instance.StartPick(players, seasonRandom);
                FinishPick();
                break;

            case SeasonState.Simulation:
                UIManager.Instance.characterTableUI.SetAllOld();
                StatisticsManager.Instance.ResetSeason();

                StartCoroutine(RunSimulation());
                break;

            case SeasonState.Result:
                StatisticsManager.Instance.RecordBattle(results);
                StatisticsManager.Instance.SaveCurrentSubSeason(CurrentSeason, CurrentSubSeason);
                AnalysisManager.Instance.AnalyzeSeason();
                ResultManager.Instance.GenerateResult(false);
                GoalManager.Instance.EvaluateAllGoals();
                PatchHistoryManager.Instance.SaveCurrentSeason();
                UIManager.Instance.patchNoteUI.Refresh();
                UIManager.Instance.characterTableUI.ReArrangetable();
                PickManager.Instance.UpdateAllCharacterPreference();
                UIManager.Instance.TurnOnReactions();
                UIManager.Instance.patchAlertUI.ClearAlerts();
                break;

            case SeasonState.Trust:
                ResourceManager.Instance.ResetCurrentSeason();
                GoalManager.Instance.CalculateGoals();
                ResourceManager.Instance.CalculateSeasonReward();
                FinishTrust();
                break;

            case SeasonState.Reward:
                ResourceManager.Instance.CheckGameOver();
                RuntimeCharacterManager.Instance.AddRandomCharacter(seasonRandom);
                UIManager.Instance.patchNoteUI.InitializeDropdown();
                UIManager.Instance.characterTableUI.GenerateTable();
                FinishReward();
                break;

            case SeasonState.End:
                isSeasonFinished = true;

                PlayerManager.Instance.UpdatePlayerCount(seasonRandom);

                OnSeasonEnd?.Invoke();

                GoalManager.Instance.ChangeGoals();
                //UIManager.Instance.dashBoardUI.SetSeasonFinish(true);
                UIManager.Instance.OpenSeasonReport();
                UIManager.Instance.seasonReportUI.Initialize(CurrentSeason);
                break;
        }
    }

    private void GeneratePlayersForCurrentSubSeason()
    {
        PlayerManager playerManager = PlayerManager.Instance;

        if (CurrentSeason == 1 && CurrentSubSeason == 1)
        {
            // 게임 최초 시작: 전체 플레이어 생성
            players = playerManager.GeneratePlayers(seasonRandom).ToList();
        }
        else if (CurrentSubSeason == 1)
        {
            // 새 시즌 첫 서브시즌: 잔존 플레이어 + 신규 유입
            players = playerManager.UpdatePlayers(seasonRandom).ToList();
        }
        else
        {
            // 같은 시즌의 다음 서브시즌: 기존 플레이어 유지
            players = playerManager.GetPlayers().ToList();
        }
    }

    private IEnumerator RunSimulation()
    {
        if (simulationLoadingPanel != null)
        {
            simulationLoadingPanel.SetActive(true);
            simulationLoadingPanel.GetComponent<LoadingPanelUI>().SetProgress(0f);
        }

        // 로딩 패널을 먼저 렌더링할 수 있도록 프레임 양보
        yield return null;

        yield return BattleSimulator.Instance.StartSimulationCoroutine(
            matches,
            seasonRandom,
            simulationResults => { results = simulationResults; },
            (completed, total) =>
            {
                if (simulationLoadingPanel != null)
                    simulationLoadingPanel.GetComponent<LoadingPanelUI>().SetProgress(completed, total);
            }
        );

        if (simulationLoadingPanel != null)
            simulationLoadingPanel.SetActive(false);

        FinishSimulation();
    }

    // Save

    public SeasonManagerSaveData CreateSaveData()
    {
        return new SeasonManagerSaveData
        {
            currentSeason = CurrentSeason,
            currentSubSeason = CurrentSubSeason,

            displaySeason = DisplaySeason,
            displaySubSeason = DisplaySubSeason,

            seasonSeed = SeasonSeed,

            currentState = (int)CurrentState,
            isSeasonFinished = isSeasonFinished
        };
    }

    public void RestoreSaveData(SeasonManagerSaveData data)
    {
        CurrentSeason = data.currentSeason;
        CurrentSubSeason = data.currentSubSeason;

        DisplaySeason = data.displaySeason;
        DisplaySubSeason = data.displaySubSeason;

        SeasonSeed = data.seasonSeed;

        CurrentState = (SeasonState)data.currentState;
        isSeasonFinished = data.isSeasonFinished;

        players = PlayerManager.Instance.GetPlayers().ToList();

        matches.Clear();
        results.Clear();

        if (UnlockManager.Instance.IsUnlocked(ADDITIONAL_SUBSEASON))
            SubSeasonCount = 4;
        else
            SubSeasonCount = 3;
    }
}