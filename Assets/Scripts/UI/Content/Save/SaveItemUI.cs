using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SaveItemUI : MonoBehaviour
{
    private string saveId;

    [Header("Buttons")]
    [SerializeField] private Button loadButton;
    [SerializeField] private Button deleteButton;

    [Header("Information")]
    [SerializeField] private TMP_Text autoSaveSeason;
    [SerializeField] private TMP_Text savedTrust;

    private void Awake()
    {
        loadButton.onClick.AddListener(LoadSelf);
        deleteButton.onClick.AddListener(DeleteSelf);
    }

    public void Init(GameSaveData data, string id)
    {
        saveId = id;

        autoSaveSeason.text = $"{data.seasonData.currentSeason} - {data.seasonData.currentSubSeason}";
        savedTrust.text = $"신뢰도 : {data.resourceData.trust:F1} %";
    }

    private void LoadSelf()
    {
        SaveManager.Instance.LoadGame(saveId);
    }

    private void DeleteSelf()
    {
        SaveManager.Instance.DeleteSave(saveId);

        Destroy(gameObject);
    }
}