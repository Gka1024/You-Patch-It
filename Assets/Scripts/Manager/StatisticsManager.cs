using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class StatisticsManager : MonoBehaviour
{
    public static StatisticsManager Instance { get; private set; }

    private Dictionary<int, CharacterStatistics> currentStatistics = new();
    private Dictionary<int, CharacterStatistics> pastStatistics = new();

    private Dictionary<(int, int), MatchupStatistics> currentMatchDatas = new();
    private Dictionary<(int, int), MatchupStatistics> pastMatchDatas = new();

    private Dictionary<int, Dictionary<int, Dictionary<int, CharacterStatistics>>> seasonStatistics = new();
    private Dictionary<int, Dictionary<int, int>> seasonBattleCounts = new(); // 각각 순서대로 메인시즌, 서브시즌, 전투 횟수
    private Dictionary<int, Dictionary<int, Dictionary<int, int>>> seasonPickCounts = new(); // 각각 순서대로 캐릭터 ID, 메인 시즌, 서브 시즌, 픽 횟수

    public bool HasPastSeasonData { get; private set; }

    public int TotalBattles { get; private set; }
    public int PastTotalBattles { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    public void Initialize(CharacterDatabase database)
    {
        currentStatistics.Clear();
        pastStatistics.Clear();

        currentMatchDatas.Clear();
        pastMatchDatas.Clear();

        seasonStatistics.Clear();
        seasonBattleCounts.Clear();
        seasonPickCounts.Clear();

        List<Character> characters = database.GetAllCharacters().ToList();

        foreach (Character character in characters)
        {
            currentStatistics.Add(character.id, new CharacterStatistics());
            pastStatistics.Add(character.id, new CharacterStatistics());

            seasonStatistics.Add(character.id, new Dictionary<int, Dictionary<int, CharacterStatistics>>());
            seasonPickCounts.Add(character.id, new Dictionary<int, Dictionary<int, int>>());
        }

        foreach (Character self in characters)
        {
            foreach (Character enemy in characters)
            {
                currentMatchDatas.Add((self.id, enemy.id), new MatchupStatistics());
                pastMatchDatas.Add((self.id, enemy.id), new MatchupStatistics());
            }
        }

        HasPastSeasonData = false;
        TotalBattles = 0;
        PastTotalBattles = 0;
    }

    // =========================================================
    // Raw Data
    // =========================================================

    public Dictionary<int, CharacterStatistics> GetAllStatistics()
        => currentStatistics;

    public CharacterStatistics GetCurrentStatistics(int characterId)
        => currentStatistics[characterId];

    public CharacterStatistics GetCurrentStatistics(RuntimeCharacter character)
        => currentStatistics[character.OriginCharacter.id];

    public CharacterStatistics GetPastStatistics(int characterId)
        => pastStatistics.TryGetValue(characterId, out var stat) ? stat : null;

    public CharacterStatistics GetPastStatistics(RuntimeCharacter character)
        => GetPastStatistics(character.OriginCharacter.id);

    public MatchupStatistics GetCurrentMatchup(int selfId, int enemyId)
        => currentMatchDatas[(selfId, enemyId)];

    public MatchupStatistics GetPastMatchup(int selfId, int enemyId)
        => pastMatchDatas[(selfId, enemyId)];

    public IReadOnlyDictionary<int, CharacterStatistics> CurrentStatistics
        => currentStatistics;

    public IReadOnlyDictionary<int, CharacterStatistics> PastStatistics
        => pastStatistics;

    public TierStatistics GetCurrentTierStatistics(RuntimeCharacter character, PlayerTier tier)
    {
        return currentStatistics[character.OriginCharacter.id].TierStatistics[tier];
    }

    public TierStatistics GetPastTierStatistics(RuntimeCharacter character, PlayerTier tier)
    {
        return pastStatistics[character.OriginCharacter.id].TierStatistics[tier];
    }

    public List<CharacterStatistics> GetSeasonStatistics(int characterId, int season)
    {
        if (seasonStatistics.TryGetValue(characterId, out var seasonData))
        {
            if (seasonData.TryGetValue(season, out var subSeasonData))
            {
                return subSeasonData
                    .OrderBy(pair => pair.Key)
                    .Select(pair => pair.Value)
                    .ToList();
            }
        }

        return new List<CharacterStatistics>();
    }

    // =========================================================
    // API
    // =========================================================

    public float GetSeasonPickRate(int characterId, int season, int teamSize)
    {
        if (teamSize <= 0)
            return 0f;

        if (!seasonPickCounts.TryGetValue(characterId, out var characterData))
            return 0f;

        if (!characterData.TryGetValue(season, out var pickData))
            return 0f;

        if (!seasonBattleCounts.TryGetValue(season, out var battleData))
            return 0f;

        int totalPickCount = 0;

        foreach (int pickCount in pickData.Values)
        {
            totalPickCount += pickCount;
        }

        int totalBattleCount = battleData.Values.DefaultIfEmpty(0).Sum();

        if (totalBattleCount <= 0)
            return 0f;

        int totalCharacterSlots = totalBattleCount * teamSize * 2;

        return (float)totalPickCount / totalCharacterSlots * 100f;
    }

    public float GetSubSeasonWinRate(int characterId, int season, int subSeason)
    {
        if (!seasonStatistics.TryGetValue(characterId, out var characterData))
            return -1f;

        if (!characterData.TryGetValue(season, out var seasonData))
            return -1f;

        if (!seasonData.TryGetValue(subSeason, out CharacterStatistics stat))
            return -1f;

        int totalMatches = stat.WinCount + stat.LoseCount;

        if (totalMatches == 0)
            return -1f;

        return (float)stat.WinCount / totalMatches * 100f;
    }

    public float GetSubSeasonPickRate(int characterId, int season, int subSeason, int teamSize)
    {
        if (teamSize <= 0)
            return -1f;

        if (!seasonPickCounts.TryGetValue(characterId, out var characterData))
            return -1f;

        if (!characterData.TryGetValue(season, out var seasonData))
            return -1f;

        if (!seasonData.TryGetValue(subSeason, out int pickCount))
            return -1f;

        if (!seasonBattleCounts.TryGetValue(season, out var battleData))
            return -1f;

        if (!battleData.TryGetValue(subSeason, out int battleCount) || battleCount <= 0)
            return -1f;

        int totalCharacterSlots = battleCount * teamSize * 2;

        return (float)pickCount / totalCharacterSlots * 100f;
    }

    public List<int> GetAvailableSeasons()
    {
        return seasonBattleCounts.Keys.OrderBy(x => x).ToList();
    }

    public List<int> GetAvailableSubSeasons(int season)
    {
        if (!seasonBattleCounts.TryGetValue(season, out var battleData))
            return new List<int>();

        return battleData.Keys.OrderBy(x => x).ToList();
    }

    // =========================================================
    // Record
    // =========================================================

    public void RecordBattle(List<BattleResult> results)
    {
        foreach (BattleResult result in results)
        {
            RecordBattle(result);
        }
    }

    public void RecordBattle(BattleResult result)
    {
        TotalBattles++;

        for (int i = 0; i < result.statistics.Red.Count; i++)
            RecordCharacter(result.statistics.Red[i], result.redTiers[i]);

        for (int i = 0; i < result.statistics.Blue.Count; i++)
            RecordCharacter(result.statistics.Blue[i], result.blueTiers[i]);

        if (result.isDraw)
            return;

        for (int i = 0; i < result.redCharacter.Count; i++)
        {
            RecordWinLose(result.redCharacter[i], result.redTiers[i], result.isRedWin);
        }

        for (int i = 0; i < result.blueCharacter.Count; i++)
        {
            RecordWinLose(result.blueCharacter[i], result.blueTiers[i], result.isBlueWin);
        }

        RecordMatchups(result);
    }

    private PlayerTier GetPlayerTier(BattleResult result, RuntimeCharacter character)
    {
        for (int i = 0; i < result.statistics.Red.Count; i++)
        {
            if (ReferenceEquals(result.statistics.Red[i].runtimeCharacter, character))
                return result.redTiers[i];
        }

        for (int i = 0; i < result.statistics.Blue.Count; i++)
        {
            if (ReferenceEquals(result.statistics.Blue[i].runtimeCharacter, character))
                return result.blueTiers[i];
        }

        return PlayerTier.Bronze;
    }

    private void RecordCharacter(CharacterBattleStatistics battleStat, PlayerTier tier)
    {
        CharacterStatistics totalStat = GetCurrentStatistics(battleStat.runtimeCharacter);

        totalStat.MatchCount++;

        totalStat.TotalDamage += battleStat.damageDealt;
        totalStat.TotalSurvivalTime += battleStat.survivalTime;
        totalStat.MoveDistance += battleStat.moveDistance;
        totalStat.AttackCount += battleStat.attackCount;
        totalStat.SkillCount += battleStat.skillCount;

        TierStatistics tierStat = totalStat.TierStatistics[tier];

        tierStat.MatchCount++;
        tierStat.TotalDamage += battleStat.damageDealt;
        tierStat.TotalSurvivalTime += battleStat.survivalTime;
        tierStat.MoveDistance += battleStat.moveDistance;
        tierStat.AttackCount += battleStat.attackCount;
        tierStat.SkillCount += battleStat.skillCount;
    }

    private void RecordWinLose(int id, PlayerTier tier, bool isWinner)
    {
        CharacterStatistics stat = GetCurrentStatistics(id);

        if (isWinner)
            stat.WinCount++;
        else
            stat.LoseCount++;

        TierStatistics tierStat = stat.TierStatistics[tier];

        if (isWinner)
            tierStat.WinCount++;
        else
            tierStat.LoseCount++;
    }

    private void RecordMatchups(BattleResult result)
    {
        foreach (CharacterBattleStatistics red in result.statistics.Red)
        {
            foreach (CharacterBattleStatistics blue in result.statistics.Blue)
            {

                bool redWin = result.isRedWin;
                bool blueWin = result.isBlueWin;

                RecordMatchup(red.runtimeCharacter, blue.runtimeCharacter, GetPlayerTier(result, red.runtimeCharacter), redWin);
                RecordMatchup(blue.runtimeCharacter, red.runtimeCharacter, GetPlayerTier(result, blue.runtimeCharacter), blueWin);
            }
        }
    }

    private void RecordMatchup(RuntimeCharacter self, RuntimeCharacter enemy, PlayerTier tier, bool isWinner)
    {
        int selfId = self.OriginCharacter.id;
        int enemyId = enemy.OriginCharacter.id;

        if (selfId == enemyId)
            return;

        MatchupStatistics matchup = currentMatchDatas[(selfId, enemyId)];
        TierMatchupStatistics tierStat = matchup.TierStatistics[tier];

        matchup.MatchCount++;
        tierStat.MatchCount++;

        if (isWinner)
        {
            matchup.WinCount++;
            tierStat.WinCount++;
        }

        // Debug.Log($"[Matchup] {self.OriginCharacter.characterName} vs {enemy.OriginCharacter.characterName} | Tier: {tier} | Winner: {isWinner} | Win: {matchup.WinCount}/{matchup.MatchCount} | Rate: {matchup.WinRate:F1}%");
    }

    // =========================================================
    // Season
    // =========================================================

    public void SaveCurrentSubSeason(int season, int subSeason)
    {
        // 1. 메인 시즌의 서브시즌별 전투 횟수 저장
        if (!seasonBattleCounts.TryGetValue(season, out var battleData))
        {
            battleData = new Dictionary<int, int>();
            seasonBattleCounts.Add(season, battleData);
        }

        // ResetSeason()이 서브시즌마다 호출되므로 현재 전투 횟수를 그대로 저장
        battleData[subSeason] = TotalBattles;

        // 2. 캐릭터별 현재 서브시즌 통계 저장
        foreach (var pair in currentStatistics)
        {
            int id = pair.Key;
            CharacterStatistics stat = pair.Value;

            // 시즌 통계 저장소 확보
            if (!seasonStatistics[id].TryGetValue(season, out var subSeasonData))
            {
                subSeasonData = new Dictionary<int, CharacterStatistics>();
                seasonStatistics[id].Add(season, subSeasonData);
            }

            // 현재 서브시즌의 통계 스냅샷 저장
            subSeasonData[subSeason] = new CharacterStatistics(stat);

            // 3. 캐릭터별 서브시즌 픽 횟수 저장
            if (!seasonPickCounts[id].TryGetValue(season, out var pickData))
            {
                pickData = new Dictionary<int, int>();
                seasonPickCounts[id].Add(season, pickData);
            }

            // 이전 서브시즌의 누적값을 빼지 않고 현재 MatchCount를 그대로 저장
            pickData[subSeason] = stat.MatchCount;
        }

        Debug.Log($"[SaveCurrentSubSeason] Season: {season}, SubSeason: {subSeason}, Battles: {TotalBattles}");
    }

    public void ResetSeason()
    {
        if (!HasPastSeasonData)
        {
            HasPastSeasonData = true;
        }
        else
        {
            MakePast();
        }

        TotalBattles = 0;

        foreach (CharacterStatistics stat in currentStatistics.Values)
            stat.Reset();

        foreach (MatchupStatistics matchup in currentMatchDatas.Values)
        {
            matchup.MatchCount = 0;
            matchup.WinCount = 0;

            foreach (TierMatchupStatistics tier in matchup.TierStatistics.Values)
            {
                tier.Reset();
            }
        }
    }

    public void MakePast()
    {
        Debug.Log("MakePast");

        pastStatistics.Clear();
        PastTotalBattles = TotalBattles;

        foreach (var pair in currentStatistics)
        {
            pastStatistics.Add(pair.Key, new CharacterStatistics(pair.Value));
        }

        pastMatchDatas.Clear();

        foreach (var pair in currentMatchDatas)
        {
            pastMatchDatas.Add(pair.Key, new MatchupStatistics(pair.Value));
        }
    }

    // Save

    private CharacterStatisticsSaveData CreateCharacterStatisticsSaveData(CharacterStatistics statistics)
    {
        CharacterStatisticsSaveData data = new()
        {
            matchCount = statistics.MatchCount,
            winCount = statistics.WinCount,
            loseCount = statistics.LoseCount,

            totalDamage = statistics.TotalDamage,
            attackCount = statistics.AttackCount,
            skillCount = statistics.SkillCount,

            moveDistance = statistics.MoveDistance,
            totalSurvivalTime = statistics.TotalSurvivalTime
        };

        foreach (var pair in statistics.TierStatistics)
        {
            TierStatistics tierStatistics = pair.Value;

            data.tierStatistics.Add(new TierStatisticsSaveData
            {
                tier = (int)pair.Key,

                matchCount = tierStatistics.MatchCount,
                winCount = tierStatistics.WinCount,
                loseCount = tierStatistics.LoseCount,

                totalDamage = tierStatistics.TotalDamage,
                totalSurvivalTime = tierStatistics.TotalSurvivalTime,
                moveDistance = tierStatistics.MoveDistance,

                attackCount = tierStatistics.AttackCount,
                skillCount = tierStatistics.SkillCount
            });
        }

        return data;
    }

    private CharacterStatistics RestoreCharacterStatistics(CharacterStatisticsSaveData data)
    {
        CharacterStatistics statistics = new()
        {
            MatchCount = data.matchCount,
            WinCount = data.winCount,
            LoseCount = data.loseCount,

            TotalDamage = data.totalDamage,
            AttackCount = data.attackCount,
            SkillCount = data.skillCount,

            MoveDistance = data.moveDistance,
            TotalSurvivalTime = data.totalSurvivalTime
        };

        foreach (TierStatisticsSaveData entry in data.tierStatistics)
        {
            PlayerTier tier = (PlayerTier)entry.tier;

            if (!statistics.TierStatistics.TryGetValue(tier, out TierStatistics tierStatistics))
                continue;

            tierStatistics.MatchCount = entry.matchCount;
            tierStatistics.WinCount = entry.winCount;
            tierStatistics.LoseCount = entry.loseCount;

            tierStatistics.TotalDamage = entry.totalDamage;
            tierStatistics.TotalSurvivalTime = entry.totalSurvivalTime;
            tierStatistics.MoveDistance = entry.moveDistance;

            tierStatistics.AttackCount = entry.attackCount;
            tierStatistics.SkillCount = entry.skillCount;
        }

        return statistics;
    }

    private MatchupStatisticsSaveData CreateMatchupStatisticsSaveData(MatchupStatistics statistics)
    {
        MatchupStatisticsSaveData data = new()
        {
            matchCount = statistics.MatchCount,
            winCount = statistics.WinCount
        };

        foreach (var pair in statistics.TierStatistics)
        {
            data.tierStatistics.Add(new TierMatchupStatisticsSaveData
            {
                tier = (int)pair.Key,
                matchCount = pair.Value.MatchCount,
                winCount = pair.Value.WinCount
            });
        }

        return data;
    }

    private MatchupStatistics RestoreMatchupStatistics(MatchupStatisticsSaveData data)
    {
        MatchupStatistics statistics = new()
        {
            MatchCount = data.matchCount,
            WinCount = data.winCount
        };

        foreach (TierMatchupStatisticsSaveData entry in data.tierStatistics)
        {
            PlayerTier tier = (PlayerTier)entry.tier;

            if (!statistics.TierStatistics.TryGetValue(tier, out TierMatchupStatistics tierStatistics))
                continue;

            tierStatistics.MatchCount = entry.matchCount;
            tierStatistics.WinCount = entry.winCount;
        }

        return statistics;
    }

    public StatisticsManagerSaveData CreateSaveData()
    {
        StatisticsManagerSaveData data = new()
        {
            hasPastSeasonData = HasPastSeasonData,
            totalBattles = TotalBattles,
            pastTotalBattles = PastTotalBattles
        };

        // 현재 / 과거 캐릭터 통계
        foreach (var pair in currentStatistics)
        {
            data.currentStatistics.Add(new CharacterStatisticsEntrySaveData
            {
                characterId = pair.Key,
                statistics = CreateCharacterStatisticsSaveData(pair.Value)
            });
        }

        foreach (var pair in pastStatistics)
        {
            data.pastStatistics.Add(new CharacterStatisticsEntrySaveData
            {
                characterId = pair.Key,
                statistics = CreateCharacterStatisticsSaveData(pair.Value)
            });
        }

        // 현재 / 과거 상성 통계
        foreach (var pair in currentMatchDatas)
        {
            data.currentMatchDatas.Add(new MatchupStatisticsEntrySaveData
            {
                selfCharacterId = pair.Key.Item1,
                enemyCharacterId = pair.Key.Item2,
                statistics = CreateMatchupStatisticsSaveData(pair.Value)
            });
        }

        foreach (var pair in pastMatchDatas)
        {
            data.pastMatchDatas.Add(new MatchupStatisticsEntrySaveData
            {
                selfCharacterId = pair.Key.Item1,
                enemyCharacterId = pair.Key.Item2,
                statistics = CreateMatchupStatisticsSaveData(pair.Value)
            });
        }

        // 시즌별 캐릭터 통계
        foreach (var characterPair in seasonStatistics)
        {
            int characterId = characterPair.Key;

            foreach (var seasonPair in characterPair.Value)
            {
                int season = seasonPair.Key;

                foreach (var subSeasonPair in seasonPair.Value)
                {
                    data.seasonStatistics.Add(new SeasonStatisticsEntrySaveData
                    {
                        characterId = characterId,
                        season = season,
                        subSeason = subSeasonPair.Key,
                        statistics = CreateCharacterStatisticsSaveData(subSeasonPair.Value)
                    });
                }
            }
        }

        // 시즌별 전투 횟수
        foreach (var seasonPair in seasonBattleCounts)
        {
            foreach (var subSeasonPair in seasonPair.Value)
            {
                data.seasonBattleCounts.Add(new SeasonBattleCountSaveData
                {
                    season = seasonPair.Key,
                    subSeason = subSeasonPair.Key,
                    battleCount = subSeasonPair.Value
                });
            }
        }

        // 시즌별 픽 횟수
        foreach (var characterPair in seasonPickCounts)
        {
            int characterId = characterPair.Key;

            foreach (var seasonPair in characterPair.Value)
            {
                foreach (var subSeasonPair in seasonPair.Value)
                {
                    data.seasonPickCounts.Add(new SeasonPickCountSaveData
                    {
                        characterId = characterId,
                        season = seasonPair.Key,
                        subSeason = subSeasonPair.Key,
                        pickCount = subSeasonPair.Value
                    });
                }
            }
        }

        return data;
    }

    public void RestoreSaveData(StatisticsManagerSaveData data)
    {
        // 현재 / 과거 캐릭터 통계
        foreach (CharacterStatisticsEntrySaveData entry in data.currentStatistics)
        {
            if (!currentStatistics.ContainsKey(entry.characterId))
                continue;

            currentStatistics[entry.characterId] =
                RestoreCharacterStatistics(entry.statistics);
        }

        foreach (CharacterStatisticsEntrySaveData entry in data.pastStatistics)
        {
            if (!pastStatistics.ContainsKey(entry.characterId))
                continue;

            pastStatistics[entry.characterId] =
                RestoreCharacterStatistics(entry.statistics);
        }

        // 현재 / 과거 상성 통계
        foreach (MatchupStatisticsEntrySaveData entry in data.currentMatchDatas)
        {
            var key = (entry.selfCharacterId, entry.enemyCharacterId);

            if (!currentMatchDatas.ContainsKey(key))
                continue;

            currentMatchDatas[key] =
                RestoreMatchupStatistics(entry.statistics);
        }

        foreach (MatchupStatisticsEntrySaveData entry in data.pastMatchDatas)
        {
            var key = (entry.selfCharacterId, entry.enemyCharacterId);

            if (!pastMatchDatas.ContainsKey(key))
                continue;

            pastMatchDatas[key] =
                RestoreMatchupStatistics(entry.statistics);
        }

        // 시즌별 캐릭터 통계
        foreach (SeasonStatisticsEntrySaveData entry in data.seasonStatistics)
        {
            if (!seasonStatistics.TryGetValue(entry.characterId, out var seasonData))
                continue;

            if (!seasonData.TryGetValue(entry.season, out var subSeasonData))
            {
                subSeasonData = new Dictionary<int, CharacterStatistics>();
                seasonData.Add(entry.season, subSeasonData);
            }

            subSeasonData[entry.subSeason] =
                RestoreCharacterStatistics(entry.statistics);
        }

        // 시즌별 전투 횟수
        foreach (SeasonBattleCountSaveData entry in data.seasonBattleCounts)
        {
            if (!seasonBattleCounts.TryGetValue(entry.season, out var battleData))
            {
                battleData = new Dictionary<int, int>();
                seasonBattleCounts.Add(entry.season, battleData);
            }

            battleData[entry.subSeason] = entry.battleCount;
        }

        // 시즌별 픽 횟수
        foreach (SeasonPickCountSaveData entry in data.seasonPickCounts)
        {
            if (!seasonPickCounts.TryGetValue(entry.characterId, out var characterData))
                continue;

            if (!characterData.TryGetValue(entry.season, out var seasonData))
            {
                seasonData = new Dictionary<int, int>();
                characterData.Add(entry.season, seasonData);
            }

            seasonData[entry.subSeason] = entry.pickCount;
        }

        HasPastSeasonData = data.hasPastSeasonData;
        TotalBattles = data.totalBattles;
        PastTotalBattles = data.pastTotalBattles;
    }
}

[Serializable]
public class MatchupStatistics
{
    public int MatchCount;
    public int WinCount;

    public Dictionary<PlayerTier, TierMatchupStatistics> TierStatistics = new();

    public float WinRate => MatchCount == 0 ?
    0f : (float)WinCount / MatchCount * 100f;

    public MatchupStatistics()
    {
        foreach (PlayerTier tier in Enum.GetValues(typeof(PlayerTier)))
        {
            TierStatistics.Add(tier, new TierMatchupStatistics());
        }
    }
    public MatchupStatistics(MatchupStatistics other)
    {
        MatchCount = other.MatchCount;
        WinCount = other.WinCount;

        TierStatistics = new();

        foreach (var pair in other.TierStatistics)
        {
            TierStatistics.Add(
                pair.Key,
                new TierMatchupStatistics(pair.Value));
        }
    }
}

public class TierMatchupStatistics
{
    public int MatchCount;
    public int WinCount;

    public float WinRate =>
        MatchCount == 0 ? 0f : (float)WinCount / MatchCount * 100f;

    public TierMatchupStatistics() { }

    public TierMatchupStatistics(TierMatchupStatistics other)
    {
        MatchCount = other.MatchCount;
        WinCount = other.WinCount;
    }

    public void Reset()
    {
        MatchCount = 0;
        WinCount = 0;
    }
}