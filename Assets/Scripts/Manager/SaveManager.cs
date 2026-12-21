using System;
using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    private string savePath;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        savePath = Path.Combine(Application.persistentDataPath, "save.json");
    }

    public void SaveGame()
    {
        GameSaveData data = CreateSaveData();

        string json = JsonUtility.ToJson(data, true);

        try
        {
            File.WriteAllText(savePath, json);
            Debug.Log($"게임 저장 완료: {savePath}");
        }
        catch (Exception e)
        {
            Debug.LogError($"게임 저장 실패: {e.Message}");
        }
    }

    public bool LoadGame()
    {
        if (!File.Exists(savePath))
        {
            Debug.Log("저장 데이터가 없습니다.");
            return false;
        }

        try
        {
            string json = File.ReadAllText(savePath);
            GameSaveData data = JsonUtility.FromJson<GameSaveData>(json);

            if (data == null)
            {
                Debug.LogError("저장 데이터를 읽을 수 없습니다.");
                return false;
            }

            RestoreSaveData(data);

            Debug.Log("게임 불러오기 완료.");
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"게임 불러오기 실패: {e.Message}");
            return false;
        }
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
        // 캐릭터 데이터 복원
        RuntimeCharacterManager.Instance.RestoreSaveData(data.runtimeCharacterData);

        // 해금 데이터 복원
        UnlockManager.Instance.RestoreSaveData(data.unlockData);

        // 플레이어 데이터 복원
        PlayerManager.Instance.RestoreSaveData(
            data.playerData,
            RuntimeCharacterManager.Instance
        );

        // 캐릭터 선호도 복원
        PickManager.Instance.RestoreSaveData(
            data.pickData,
            RuntimeCharacterManager.Instance
        );

        // 패치 기록 복원
        PatchHistoryManager.Instance.RestoreSaveData(
            data.patchHistoryData,
            RuntimeCharacterManager.Instance
        );

        // 자원 및 통계 복원
        ResourceManager.Instance.RestoreSaveData(data.resourceData);
        StatisticsManager.Instance.RestoreSaveData(data.statisticsData);

        // 시즌 데이터 복원
        SeasonManager.Instance.RestoreSaveData(data.seasonData);
    }
}