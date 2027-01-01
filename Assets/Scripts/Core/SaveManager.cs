using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    [SerializeField] private Transform saveItemContainer;
    [SerializeField] private Transform saveItemContainerLoadOnly;
    [SerializeField] private SaveItemUI saveItemPrefab;

    [SerializeField] private Dictionary<string, GameSaveData> saveDatas = new();

    private string saveDirectory;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        saveDirectory = Path.Combine(
            Application.persistentDataPath,
            "Saves"
        );

        Directory.CreateDirectory(saveDirectory);
    }

    public void SaveGame()
    {
        GameSaveData data = CreateSaveData();

        string saveId = Guid.NewGuid().ToString();

        saveDatas.Add(saveId, data);

        string json = JsonUtility.ToJson(data, true);
        string path = GetSavePath(saveId);

        try
        {
            File.WriteAllText(path, json);

            CreateSaveItem(data, saveId);
        }
        catch (Exception e)
        {
            saveDatas.Remove(saveId);
            Debug.LogError($"게임 저장 실패: {e.Message}");
        }
    }

    public bool LoadGame(string saveId)
    {
        if (!saveDatas.TryGetValue(saveId, out GameSaveData data))
        {
            return false;
        }

        return LoadGame(data);
    }

    public bool LoadGame(GameSaveData data)
    {
        if (data == null)
        {
            Debug.LogError("저장 데이터를 읽을 수 없습니다.");
            return false;
        }

        RestoreSaveData(data);

        Debug.Log("게임 불러오기 완료.");
        UIManager.Instance.PrepareGame();
        return true;
    }

    private string GetSavePath(string saveId)
    {
        return Path.Combine(saveDirectory, $"save_{saveId}.json");
    }

    private GameSaveData CreateSaveData()
    {
        GameSaveData data = new();

        data.runtimeCharacterData = RuntimeCharacterManager.Instance.CreateSaveData();
        data.playerData = PlayerManager.Instance.CreateSaveData();
        data.pickData = PickManager.Instance.CreateSaveData();
        data.patchHistoryData = PatchHistoryManager.Instance.CreateSaveData();

        data.resourceData = ResourceManager.Instance.CreateSaveData();
        data.unlockData = UnlockManager.Instance.CreateSaveData();
        data.seasonData = SeasonManager.Instance.CreateSaveData();
        data.statisticsData = StatisticsManager.Instance.CreateSaveData();

        return data;
    }

    private void RestoreSaveData(GameSaveData data)
    {
        RuntimeCharacterManager.Instance.RestoreSaveData(data.runtimeCharacterData);

        UnlockManager.Instance.RestoreSaveData(data.unlockData);

        PlayerManager.Instance.RestoreSaveData(
            data.playerData,
            RuntimeCharacterManager.Instance
        );

        PickManager.Instance.RestoreSaveData(
            data.pickData,
            RuntimeCharacterManager.Instance
        );

        PatchHistoryManager.Instance.RestoreSaveData(
            data.patchHistoryData,
            RuntimeCharacterManager.Instance
        );

        ResourceManager.Instance.RestoreSaveData(data.resourceData);
        StatisticsManager.Instance.RestoreSaveData(data.statisticsData);

        SeasonManager.Instance.RestoreSaveData(data.seasonData);
    }

    private void CreateSaveItem(GameSaveData data, string saveId)
    {
        SaveItemUI item = Instantiate(saveItemPrefab, saveItemContainer);
        SaveItemUI itemLoadOnly = Instantiate(saveItemPrefab, saveItemContainerLoadOnly);

        item.Init(data, saveId);
        itemLoadOnly.Init(data, saveId);
    }

    public void DeleteSave(string saveId)
    {
        string path = GetSavePath(saveId);

        if (!File.Exists(path))
            return;

        try
        {
            File.Delete(path);
            Debug.Log($"세이브 삭제 완료: {saveId}");
        }
        catch (Exception e)
        {
            Debug.LogError($"세이브 삭제 실패: {e.Message}");
        }
    }

    public void RefreshSaveList()
    {
        // 기존 UI 제거
        foreach (Transform child in saveItemContainer)
        {
            Destroy(child.gameObject);
        }

        // 저장 파일 검색
        string[] saveFiles = Directory.GetFiles(
            saveDirectory,
            "save_*.json"
        );

        foreach (string path in saveFiles)
        {
            try
            {
                string json = File.ReadAllText(path);

                GameSaveData data =
                    JsonUtility.FromJson<GameSaveData>(json);

                if (data == null)
                    continue;

                string saveId = Path.GetFileNameWithoutExtension(path)
                    .Replace("save_", "");

                CreateSaveItem(data, saveId);
                saveDatas.Add(saveId, data);
            }
            catch (System.Exception e)
            {
                Debug.LogError(
                    $"세이브 파일 읽기 실패: {path}\n{e.Message}"
                );
            }
        }
    }
}