using System;

[Serializable]
public class GameSaveData
{
    public int saveVersion = 1;

    public RuntimeCharacterManagerSaveData runtimeCharacterData;
    public PlayerManagerSaveData playerData;
    public PickManagerSaveData pickData;
    public PatchHistoryManagerSaveData patchHistoryData;

    public ResourceManagerSaveData resourceData;
    public UnlockManagerSaveData unlockData;
    public SeasonManagerSaveData seasonData;
    public StatisticsManagerSaveData statisticsData;
}