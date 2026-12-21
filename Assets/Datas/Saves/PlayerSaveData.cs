using System;
using System.Collections.Generic;

[Serializable]
public class PlayerSaveData
{
    public int profileId;
    public int tier;

    public float reactionTime;
    public float consistency;
    public float executionSkill;
    public float decisionAccuracy;

    public float metaKnowledge;

    public float metaDependence;
    public float riskTaking;

    public int preferenceShape;

    public List<ClassPreferenceSaveData> classPreferences = new();
    public List<KnownPickRateSaveData> knownPickRates = new();
}

[Serializable]
public class ClassPreferenceSaveData
{
    public int characterRole;
    public float preference;
}

[Serializable]
public class KnownPickRateSaveData
{
    public int characterId;
    public float pickRate;
}

[Serializable]
public class PlayerManagerSaveData
{
    public int currentPlayerCount;
    public List<PlayerSaveData> players = new();
}

[Serializable]
public class RuntimeCharacterManagerSaveData
{
    public List<RuntimeCharacterSaveData> characters = new();
    public List<int> lockedCharacterIds = new();
    public List<int> additionalCharacterIds = new();
}

[Serializable]
public class RuntimeCharacterSaveData
{
    public int characterId;
    public List<CharacterStatSaveData> stats = new();
}

[Serializable]
public class CharacterStatSaveData
{
    public int statType;
    public float value;
}

[Serializable]
public class PickManagerSaveData
{
    public List<CharacterPreferenceSaveData> characterPreferences = new();
}

[Serializable]
public class CharacterPreferenceSaveData
{
    public int characterId;
    public float preference;
}

[Serializable]
public class PatchHistoryManagerSaveData
{
    public List<PatchHistorySaveData> histories = new();
    public List<PatchRecordSaveData> currentSeasonRecords = new();
}

[Serializable]
public class PatchHistorySaveData
{
    public int characterId;
    public int season;
    public int subSeason;
    public float winrate;
    public float pickrate;
    public List<PatchRecordSaveData> records = new();
}

[Serializable]
public class PatchRecordSaveData
{
    public int characterId;
    public string patchDescription;

    public List<CharacterStatSaveData> beforeStats = new();
    public List<CharacterStatSaveData> afterStats = new();

    public List<CharacterPatchSaveData> patches = new();
}

[Serializable]
public class CharacterPatchSaveData
{
    public int statType;
    public float before;
    public float after;
}

[Serializable]
public class ResourceManagerSaveData
{
    public int developResource;
    public float trust;
    public int money;

    public float curSeasonTrust;
    public int curSeasonResource;
    public int curSeasonIncome;
    public int curSeasonOutcome;
}

[Serializable]
public class UnlockManagerSaveData
{
    public List<int> unlockedIds = new();
}

[Serializable]
public class SeasonManagerSaveData
{
    public int currentSeason;
    public int currentSubSeason;

    public int displaySeason;
    public int displaySubSeason;

    public int seasonSeed;

    public int currentState;
    public bool isSeasonFinished;
}

[Serializable]
public class CharacterStatisticsSaveData
{
    public int matchCount;
    public int winCount;
    public int loseCount;

    public float totalDamage;
    public int attackCount;
    public int skillCount;

    public float moveDistance;
    public float totalSurvivalTime;

    public List<TierStatisticsSaveData> tierStatistics = new();
}

[Serializable]
public class TierStatisticsSaveData
{
    public int tier;

    public int matchCount;
    public int winCount;
    public int loseCount;

    public float totalDamage;
    public float totalSurvivalTime;
    public float moveDistance;

    public int attackCount;
    public int skillCount;
}

[Serializable]
public class StatisticsManagerSaveData
{
    public List<CharacterStatisticsEntrySaveData> currentStatistics = new();
    public List<CharacterStatisticsEntrySaveData> pastStatistics = new();

    public List<MatchupStatisticsEntrySaveData> currentMatchDatas = new();
    public List<MatchupStatisticsEntrySaveData> pastMatchDatas = new();

    public List<SeasonStatisticsEntrySaveData> seasonStatistics = new();
    public List<SeasonBattleCountSaveData> seasonBattleCounts = new();
    public List<SeasonPickCountSaveData> seasonPickCounts = new();

    public bool hasPastSeasonData;
    public int totalBattles;
    public int pastTotalBattles;
}

[Serializable]
public class CharacterStatisticsEntrySaveData
{
    public int characterId;
    public CharacterStatisticsSaveData statistics;
}

[Serializable]
public class MatchupStatisticsEntrySaveData
{
    public int selfCharacterId;
    public int enemyCharacterId;
    public MatchupStatisticsSaveData statistics;
}

[Serializable]
public class MatchupStatisticsSaveData
{
    public int matchCount;
    public int winCount;

    public List<TierMatchupStatisticsSaveData> tierStatistics = new();
}

[Serializable]
public class TierMatchupStatisticsSaveData
{
    public int tier;
    public int matchCount;
    public int winCount;
}

[Serializable]
public class SeasonStatisticsEntrySaveData
{
    public int characterId;
    public int season;
    public int subSeason;
    public CharacterStatisticsSaveData statistics;
}

[Serializable]
public class SeasonBattleCountSaveData
{
    public int season;
    public int subSeason;
    public int battleCount;
}

[Serializable]
public class SeasonPickCountSaveData
{
    public int characterId;
    public int season;
    public int subSeason;
    public int pickCount;
}