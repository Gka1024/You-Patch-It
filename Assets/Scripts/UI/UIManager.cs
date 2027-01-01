using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public WindowManager windowManager;

    [SerializeField] public Dictionary<CharacterRole, Sprite> roleSymbols = new();

    [SerializeField] public Dictionary<AppType, DesktopIconUI> appDesk = new();
    [SerializeField] public Dictionary<AppType, ApplicationWindow> appWindow = new();
    [SerializeField] public Dictionary<AppType, TaskbarIcon> appTask = new();

    public CharacterTableUI characterTableUI;
    public BottomSkillDescriptionUI skillDescriptionUI;
    public CharacterStatsUI inspectorUI;
    public CharacterPreviewUI previewUI;
    public CharacterWinRateGraphUI winRateGraphUI;
    public UnlockUI upgradeUI;
    public DeveloperGoalUI goalUI;
    public SeasonReportUI seasonReportUI;
    public MailUI mailUI;
    public CommunityUI communityUI;
    public SettingsUI settingsUI;
    public PatchAlertUI patchAlertUI;
    public PatchNoteUI patchNoteUI;

    public StartMenu startMenu;

    public GameObject gameOverWindow;
    public GameObject gameExitMenu;
    public GameObject goalAlert;
    public GameObject tooltipOverlay;

    public GameObject Title;
    public GameObject Prologue;
    public GameObject LoadOnly;
    public GameObject SettingsTitle;

    void Awake()
    {
        Instance = this;
    }

    public void OnCharacterClick(RuntimeCharacter character)
    {
        inspectorUI.Showcharacter(character);
        skillDescriptionUI.Initialize(character.OriginCharacter, roleSymbols[character.OriginCharacter.role]);
        previewUI.SetCharacter(character.OriginCharacter);
        if (appWindow.TryGetValue(AppType.Stats, out var window))
        {
            if (!window.isActiveAndEnabled)
            {
                windowManager.OpenApplication(AppType.Stats);
            }
        }
    }

    public void OnClickSeasonReportItem(RuntimeCharacter character)
    {
        patchNoteUI.Start();
        patchNoteUI.ShowCharacterOnSeasonReport(character);
        windowManager.OpenApplication(AppType.Patchnote);
    }

    public void RefreshStartMenu()
    {
        startMenu.RefreshContent();
    }

    public void SetGameOverMenu(bool show)
    {
        gameOverWindow.SetActive(true);
    }

    public void TurnOnReactions()
    {
        communityUI.StartLoop();
    }

    public void OpenGoalWindow(bool showAlert = false)
    {
        //        goalAlert.SetActive(showAlert);
        windowManager.OpenApplication(AppType.Goal);
    }

    public void OpenSeasonReport()
    {
        windowManager.OpenApplication(AppType.Report);
    }

    public void OpenPatchNote()
    {
        windowManager.OpenApplication(AppType.Patchnote);
    }

    public void RegisterPatch(PatchRecord record)
    {
        patchAlertUI.RegisterPatch(record);
    }

    public void OpenGameExitMenu()
    {
        gameExitMenu.SetActive(true);
    }

    public GameObject ShowTooltipOverlay(string name, string desc)
    {
        if (!SettingsManager.Instance.Settings.ui.showTooltip)
            return null;

        tooltipOverlay.SetActive(true);

        Tooltip descriptionUI = tooltipOverlay.GetComponent<Tooltip>();

        descriptionUI.Initialize(name, desc);
        descriptionUI.SetPosition(Input.mousePosition);

        return tooltipOverlay;
    }

    public void RemoveTooltipOverlay()
    {
        tooltipOverlay.SetActive(false);
    }

    public void OnClickMailAlert()
    {
        windowManager.OpenApplication(AppType.Mail);
    }

    public void PrepareGame()
    {
        Title.SetActive(false);
        Prologue.SetActive(false);
        LoadOnly.SetActive(false);
        SettingsTitle.SetActive(false);
    }

}

/*
 [Header("Base Tabs")]
    public DashBoardUI dashBoardUI;
    public UpDisplayUI upDisplayUI;
    public BottomDisplayUI bottomDisplayUI;
    public CharacterTableUI characterTableUI;
    public InspectorUI inspectorUI;
    public PatchAlertUI alertUI;

    [Header("Additional Tabs")]
    public PatchNoteUI patchNoteUI;
    public CharacterWinRateGraphUI graphUI;
     public SeasonReportUI seasonReportUI;
    public DeveloperGoalUI developerGoalUI;
   
    [Header("PopUps")]
    public GameObject InstantDescription;
    public EncounterPopupUI encounterPopupUI;
    public CharacterPreviewUI characterPreviewPopupUI;

    [Header("TextAlerts")]
    public GameObject ShowLackResourceAlert;
    public GameObject GameOverText;
    public GameObject GoalUnsetAlert;

    void Awake()
    {
        Instance = this;
    }

    public GameObject SpawnInstantDesc(string name, string desc)
    {
        InstantDescription.SetActive(true);

        InstantDescriptionUI descriptionUI =
            InstantDescription.GetComponent<InstantDescriptionUI>();

        descriptionUI.Initialize(name, desc);
        descriptionUI.SetPosition(Input.mousePosition);

        return InstantDescription;
    }

    public void DespawnInstantDesc()
    {
        InstantDescription.SetActive(false);
    }

    */
