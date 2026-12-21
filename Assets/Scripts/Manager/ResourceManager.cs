using UnityEngine;

public class ResourceManager : MonoBehaviour
{
    public static ResourceManager Instance { get; private set; }

    [Header("Resource")]
    [SerializeField] private int developResource = 300;

    [Header("Trust")]
    [SerializeField]
    [Range(0, 100)]
    private float trust = 50f;

    [Header("Money")]
    [SerializeField] private int money = 1000;

    public int GetTrust => Mathf.RoundToInt(trust);
    public int GetDevelop => developResource;
    public int GetMoney => money;

    public float CurSeasonTrust { get; private set; }
    public int CurSeasonResource { get; private set; }
    public int CurSeasonIncome { get; private set; }
    public int CurSeasonOutcome { get; private set; }

    private const int REDUCE_TRUST_DECREASE_I = 3011;
    private const int REDUCE_TRUST_DECREASE_II = 3012;

    private void Awake()
    {
        Instance = this;
    }

    public void SetStartResource(float trust, int dv, int money)
    {
        this.trust = trust;
        this.developResource = dv;
        this.money = money;
    }

    public void ResetCurrentSeason()
    {
        CurSeasonResource = 0;
        CurSeasonTrust = 0;
        CurSeasonIncome = 0;
        CurSeasonOutcome = 0;
    }

    public void CalculateSeasonReward()
    {
        int developResource = BalanceEvaluationManager.Instance.CalculateSeasonDevelopResource();
        float trust = BalanceEvaluationManager.Instance.CalculateSeasonTrust();
        int money = BalanceEvaluationManager.Instance.CalculateMoney();
        int operatingCost = BalanceEvaluationManager.Instance.CalculateOperatingCost();

        AddDevelopResource(developResource);
        AddTrust(trust);
        AddMoney(money);
        SpendMoney(operatingCost);

        CurSeasonResource += developResource;
        CurSeasonTrust += trust;
        CurSeasonIncome += money;
        CurSeasonOutcome += operatingCost;

        UIManager.Instance.RefreshStartMenu();

        Debug.Log($"Reward : +{developResource} Develop / {trust:+0;-0;0} Trust / +{money} Money / -{operatingCost} Operating Cost");
    }

    //====================================================
    // Reward
    //====================================================

    public void CheckGameOver()
    {
        if (trust <= 0)
        {
            GameManager.Instance.GameOver();
        }
    }

    public void GiveSeasonReward(int develop, float trustPoint, int money)
    {
        CurSeasonResource += AddDevelopResource(develop);
        CurSeasonTrust += AddTrust(trustPoint);
        AddMoney(money);

        UIManager.Instance.RefreshStartMenu();
    }

    public void AddReward(GoalReward reward)
    {
        CurSeasonResource += AddDevelopResource(reward.DevelopResource);
        CurSeasonTrust += AddTrust(reward.TrustPoint);

        UIManager.Instance.RefreshStartMenu();
    }

    //====================================================
    // Trust
    //====================================================

    public float AddTrust(float amount)
    {
        if (amount >= 0)
        {
            float multiplier = Mathf.Pow((100f - trust) / 100f, 1.5f);
            trust += amount * multiplier;
        }
        else
        {
            float value = amount;
            value += UnlockManager.Instance.IsUnlocked(REDUCE_TRUST_DECREASE_I) ?
            UnlockManager.Instance.IsUnlocked(REDUCE_TRUST_DECREASE_II) ? 0.8f : 0.9f : 1.0f;

            trust += value;
        }

        trust = Mathf.Clamp(trust, 0, 100);

        if (trust <= 0)
        {
            Debug.Log("Game Over");
            // TODO : GameOver
        }

        return amount;
    }

    //====================================================
    // Develop Resource
    //====================================================

    public int AddDevelopResource(int amount)
    {
        if (amount < 0)
        {
            SpendDevelopResource(-amount);
            return amount;
        }

        developResource += Mathf.Max(0, amount);
        return amount;
    }

    public bool SpendDevelopResource(int amount)
    {
        if (developResource < amount)
            return false;

        developResource -= amount;

        UIManager.Instance.RefreshStartMenu();

        return true;
    }

    //====================================================
    // Money
    //====================================================

    public void AddMoney(int amount)
    {
        this.money += amount;
    }

    public bool SpendMoney(int amount)
    {
        if (money < amount)
        {
            return false;
        }

        money -= amount;

        return true;
    }

    // Save

    public ResourceManagerSaveData CreateSaveData()
    {
        return new ResourceManagerSaveData
        {
            developResource = developResource,
            trust = trust,
            money = money,

            curSeasonTrust = CurSeasonTrust,
            curSeasonResource = CurSeasonResource,
            curSeasonIncome = CurSeasonIncome,
            curSeasonOutcome = CurSeasonOutcome
        };
    }

    public void RestoreSaveData(ResourceManagerSaveData data)
    {
        developResource = data.developResource;
        trust = Mathf.Clamp(data.trust, 0f, 100f);
        money = data.money;

        CurSeasonTrust = data.curSeasonTrust;
        CurSeasonResource = data.curSeasonResource;
        CurSeasonIncome = data.curSeasonIncome;
        CurSeasonOutcome = data.curSeasonOutcome;

        UIManager.Instance.RefreshStartMenu();
    }
}