using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PatchHistoryManager : MonoBehaviour
{
    public static PatchHistoryManager Instance { get; private set; }

    public PatchManager patchManager;

    private readonly List<PatchRecord> currentSeasonRecords = new();

    private readonly Dictionary<int, List<PatchHistory>> histories = new();

    private void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        patchManager.OnPatchApplied += AddRecord;
    }

    private void OnDisable()
    {
        if (PatchManager.Instance != null)
            PatchManager.Instance.OnPatchApplied -= AddRecord;
    }

    private void AddRecord(PatchRecord record)
    {
        Debug.Log(record.PatchDescription);
        currentSeasonRecords.Add(record);
    }

    public void SaveCurrentSeason()
    {
        Debug.Log($"SaveCurrentSeason : {currentSeasonRecords.Count}");

        foreach (RuntimeCharacter character in RuntimeCharacterManager.Instance.GetAllCharacters())
        {
            List<PatchRecord> records =
                currentSeasonRecords
                .Where(x => x.Character == character)
                .ToList();

            PatchHistory history =
                new PatchHistory(
                    character,
                    SeasonManager.Instance.DisplaySeason,
                    SeasonManager.Instance.DisplaySubSeason,
                    AnalysisManager.Instance.GetAnalysis(character, AnalysisItem.Winrate).CurrentValue,
                    AnalysisManager.Instance.GetPickRate(character),
                    records);

            int id = character.OriginCharacter.id;

            if (!histories.ContainsKey(id))
                histories.Add(id, new List<PatchHistory>());

            histories[id].Add(history);
        }

        currentSeasonRecords.Clear();
    }

    public IReadOnlyList<PatchHistory> GetHistory(RuntimeCharacter character, int season)
    {
        List<PatchHistory> result = new();

        foreach (PatchHistory history in GetHistories(character))
        {
            if (history.Season == season)
            {
                result.Add(history);
            }
        }

        return result;
    }

    public IReadOnlyList<PatchHistory> GetHistories(RuntimeCharacter character)
    {
        if (histories.TryGetValue(character.OriginCharacter.id, out var list))
            return list;

        return Array.Empty<PatchHistory>();
    }

    public void Clear()
    {
        histories.Clear();
        currentSeasonRecords.Clear();
    }

    // Save

    public PatchHistoryManagerSaveData CreateSaveData()
    {
        PatchHistoryManagerSaveData data = new();

        foreach (var pair in histories)
        {
            foreach (PatchHistory history in pair.Value)
            {
                PatchHistorySaveData historyData = new()
                {
                    characterId = pair.Key,
                    season = history.Season,
                    subSeason = history.SubSeason,
                    winrate = history.Winrate,
                    pickrate = history.Pickrate
                };

                foreach (PatchRecord record in history.Records)
                    historyData.records.Add(CreatePatchRecordSaveData(record));

                data.histories.Add(historyData);
            }
        }

        foreach (PatchRecord record in currentSeasonRecords)
            data.currentSeasonRecords.Add(CreatePatchRecordSaveData(record));

        return data;
    }

    public void RestoreSaveData(PatchHistoryManagerSaveData data, RuntimeCharacterManager characterManager)
    {
        histories.Clear();
        currentSeasonRecords.Clear();

        foreach (PatchHistorySaveData historyData in data.histories)
        {
            RuntimeCharacter character = characterManager.GetRuntimeCharacter(historyData.characterId);

            if (character == null)
            {
                Debug.LogWarning($"PatchHistory 복원 실패: Character ID {historyData.characterId}");
                continue;
            }

            List<PatchRecord> records = new();

            foreach (PatchRecordSaveData recordData in historyData.records)
            {
                PatchRecord record = RestorePatchRecord(recordData, characterManager);

                if (record != null)
                    records.Add(record);
            }

            PatchHistory history = new PatchHistory(
                character,
                historyData.season,
                historyData.subSeason,
                historyData.winrate,
                historyData.pickrate,
                records);

            if (!histories.ContainsKey(historyData.characterId))
                histories.Add(historyData.characterId, new List<PatchHistory>());

            histories[historyData.characterId].Add(history);
        }

        foreach (PatchRecordSaveData recordData in data.currentSeasonRecords)
        {
            PatchRecord record = RestorePatchRecord(recordData, characterManager);

            if (record != null)
                currentSeasonRecords.Add(record);
        }
    }

    private List<CharacterStatSaveData> CreateSnapshotSaveData(RuntimeCharacterSnapshot snapshot)
    {
        List<CharacterStatSaveData> data = new();

        foreach (var pair in snapshot.Stats)
        {
            data.Add(new CharacterStatSaveData
            {
                statType = (int)pair.Key,
                value = pair.Value.CurrentValue
            });
        }

        return data;
    }

    private RuntimeCharacterSnapshot RestoreSnapshot(List<CharacterStatSaveData> data)
    {
        RuntimeCharacterSnapshot snapshot = new();

        foreach (CharacterStatSaveData entry in data)
        {
            snapshot.Stats.Add(
                (CharacterStatType)entry.statType,
                new RuntimeStatSnapshot(entry.value));
        }

        return snapshot;
    }

    private PatchRecordSaveData CreatePatchRecordSaveData(PatchRecord record)
    {
        PatchRecordSaveData data = new()
        {
            characterId = record.Character.OriginCharacter.id,
            patchDescription = record.PatchDescription,
            beforeStats = CreateSnapshotSaveData(record.Before),
            afterStats = CreateSnapshotSaveData(record.After)
        };

        foreach (CharacterPatch patch in record.Patches)
        {
            data.patches.Add(new CharacterPatchSaveData
            {
                statType = (int)patch.StatType,
                before = patch.Before,
                after = patch.After
            });
        }

        return data;
    }

    private PatchRecord RestorePatchRecord(PatchRecordSaveData data, RuntimeCharacterManager characterManager)
    {
        RuntimeCharacter character = characterManager.GetRuntimeCharacter(data.characterId);

        if (character == null)
        {
            Debug.LogWarning($"PatchRecord 복원 실패: Character ID {data.characterId}");
            return null;
        }

        List<CharacterPatch> patches = new();

        foreach (CharacterPatchSaveData patch in data.patches)
        {
            patches.Add(new CharacterPatch(
                (CharacterStatType)patch.statType,
                patch.before,
                patch.after));
        }

        return new PatchRecord(
            character,
            RestoreSnapshot(data.beforeStats),
            RestoreSnapshot(data.afterStats),
            patches,
            data.patchDescription);
    }
}