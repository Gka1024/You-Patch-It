using System;
using System.Collections.Generic;

public class RuntimeCharacter
{
    public Character OriginCharacter { get; }
    public Dictionary<CharacterStatType, RuntimeStat> Stats { get; } = new();

    public event Action OnStatChanged;

    public RuntimeCharacter(Character character)
    {
        OriginCharacter = character;
        foreach (var stat in character.stats)
        {
            Stats.Add(stat.statType, new RuntimeStat(stat.value));
        }
    }

    public float GetStat(CharacterStatType stat)
    {
        return Stats[stat].CurrentValue;
    }

    public void Patch(List<CharacterPatch> patches)
    {
        foreach (var patch in patches)
        {
            Patch(patch.StatType, patch.After);
        }
    }

    public void Patch(CharacterStatType stat, float value)
    {
        Stats[stat].SetValue(value);

        OnStatChanged?.Invoke();
    }

    public RuntimeCharacterSnapshot CreateSnapshot()
    {
        return new RuntimeCharacterSnapshot(this);
    }

    public void RestoreSnapshot(RuntimeCharacterSnapshot snapshot)
    {
        foreach (var pair in snapshot.Stats)
        {
            Stats[pair.Key].RestoreSnapshot(pair.Value);
        }

        OnStatChanged?.Invoke();
    }

    public void Reset()
    {
        foreach (var stat in Stats.Values)
        {
            stat.Reset();
        }
    }

    public RuntimeCharacterSaveData CreateSaveData()
    {
        RuntimeCharacterSaveData data = new RuntimeCharacterSaveData
        {
            characterId = OriginCharacter.id
        };

        foreach (var pair in Stats)
        {
            data.stats.Add(new CharacterStatSaveData
            {
                statType = (int)pair.Key,
                value = pair.Value.CurrentValue
            });
        }

        return data;
    }

    public void RestoreStats(List<CharacterStatSaveData> data)
    {
        foreach (CharacterStatSaveData entry in data)
        {
            CharacterStatType statType = (CharacterStatType)entry.statType;

            if (!Stats.TryGetValue(statType, out RuntimeStat stat))
                continue;

            stat.SetValue(entry.value);
        }

        OnStatChanged?.Invoke();
    }
}

public class RuntimeCharacterSnapshot
{
    public Dictionary<CharacterStatType, RuntimeStatSnapshot> Stats { get; }

    public RuntimeCharacterSnapshot(RuntimeCharacter character)
    {
        Stats = new();

        foreach (var pair in character.Stats)
        {
            Stats.Add(pair.Key, pair.Value.CreateSnapshot());
        }
    }

    public RuntimeCharacterSnapshot()
    {
        Stats = new();
    }
}