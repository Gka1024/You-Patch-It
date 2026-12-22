using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StartMenu : MonoBehaviour
{
    [SerializeField] private bool isMenuOpen;
    [SerializeField] private Button startButton;
    [SerializeField] private Animator menuAnimator;

    [SerializeField] private TMP_Text TrustPointText;
    [SerializeField] private TMP_Text DevelopResourceText;
    [SerializeField] private TMP_Text PlayersCountText;
    [SerializeField] private TMP_Text MoneyText;

    [SerializeField] private Button gameExitButton;

    private static readonly int OpenHash = Animator.StringToHash("Open");
    private static readonly int CloseHash = Animator.StringToHash("Close");

    void Awake()
    {
        isMenuOpen = false;
        startButton.onClick.AddListener(ToggleMenu);
        gameExitButton.onClick.AddListener(OpenGameExitMenu);
    }

    void Start()
    {
        InputManager.Instance.OnWindowPressed += ToggleMenu;
    }

    public void ToggleMenu()
    {
        if (isMenuOpen)
        {
            Close();
        }
        else
        {
            Open();
        }
    }

    private void OpenGameExitMenu()
    {
        UIManager.Instance.OpenGameExitMenu();
    }

    public void Open()
    {
        if (!isMenuOpen)
        {
            isMenuOpen = true;
            menuAnimator.SetTrigger(OpenHash);
        }
    }

    public void Close()
    {
        if (isMenuOpen)
        {
            isMenuOpen = false;
            menuAnimator.SetTrigger(CloseHash);
        }
    }

    public void RefreshContent()
    {
        Debug.Log("UpdisplayUI refresh");
        //SeasonText.text = $"시즌 데이터 : {SeasonManager.Instance.DisplaySeason} - {SeasonManager.Instance.DisplaySubSeason}";
        TrustPointText.text = $"{ResourceManager.Instance.GetTrust}%";
        DevelopResourceText.text = $"{ResourceManager.Instance.GetDevelop}";
        PlayersCountText.text = $"{PlayerManager.Instance.CurrentPlayerCount}";
        MoneyText.text = $"{ResourceManager.Instance.GetMoney}";
    }

}

