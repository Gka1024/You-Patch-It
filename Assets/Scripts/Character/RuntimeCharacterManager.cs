using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class RuntimeCharacterManager : MonoBehaviour
{
    public static RuntimeCharacterManager Instance;
    [SerializeField] private CharacterDatabase characterDatabase;

    [SerializeField] private PickManager pickManager;

    [SerializeField] private List<int> startingCharacterIds = new();
    [SerializeField] private List<int> primalAdditionalCharacterIds = new();

    private readonly HashSet<Character> lockedCharacters = new();
    public int LockedCharacterCount => lockedCharacters.Count;

    private Dictionary<int, RuntimeCharacter> runtimeCharacters = new();
    public int CharacterCount => runtimeCharacters.Count;

    public RuntimeCharacter AddedRuntimeCharacter { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            return;
        }
    }

    public void Initialize(CharacterDatabase database) // 게임 처음 실행할 때 한번만 실행
    {
        characterDatabase = database;

        runtimeCharacters.Clear();
        lockedCharacters.Clear();

        foreach (Character character in database.GetAllCharacters())
        {
            if (startingCharacterIds.Contains(character.id))
            {
                AddRuntimeCharacter(character.id);
            }
            else if (primalAdditionalCharacterIds.Contains(character.id))
            {
                continue;
            }
            else
            {
                lockedCharacters.Add(character);
            }
        }

        AddedRuntimeCharacter = null;
    }

    public RuntimeCharacter AddRandomCharacter(System.Random random)
    {
        if (primalAdditionalCharacterIds.Count > 0)
        {
            int id = primalAdditionalCharacterIds[0];

            RuntimeCharacter character = AddRuntimeCharacter(id);
            primalAdditionalCharacterIds.RemoveAt(0);

            return character;
        }

        if (!HasLockedCharacter())
        {
            AddedRuntimeCharacter = null;
            return null;
        }

        int index = random.Next(lockedCharacters.Count);
        Character selected = lockedCharacters.ElementAt(index);

        lockedCharacters.Remove(selected);

        return AddRuntimeCharacter(selected.id, true);
    }

    private RuntimeCharacter AddRuntimeCharacter(int id, bool Showlog = false)
    {
        RuntimeCharacter runtime = new RuntimeCharacter(characterDatabase.GetCharacter(id));

        runtimeCharacters.Add(id, runtime);
        AddedRuntimeCharacter = runtime;
        pickManager.UpdateCharacterPreference(runtime, 0);

        if (Showlog) Debug.Log($"새 캐릭터 추가 : {runtime.OriginCharacter.characterName}");

        return runtime;
    }

    public void RegisterRuntimeCharacter(RuntimeCharacter character)
    {
        runtimeCharacters.Add(character.OriginCharacter.id, character);
    }

    public RuntimeCharacter GetRuntimeCharacter(int id)
    {
        runtimeCharacters.TryGetValue(id, out RuntimeCharacter character);

        return character;
    }

    public RuntimeCharacter GetRuntimeCharacter(Character character)
    {
        runtimeCharacters.TryGetValue(character.id, out RuntimeCharacter runtimeCharacter);

        return runtimeCharacter;
    }

    public bool HasLockedCharacter()
    {
        return lockedCharacters.Count > 0;
    }

    public List<RuntimeCharacter> GetCharactersInRole(CharacterRole role)
    {
        List<RuntimeCharacter> result = new();

        foreach (var kvp in runtimeCharacters)
        {
            if (kvp.Value.OriginCharacter.role == role)
            {
                result.Add(kvp.Value);
            }
        }

        return result;
    }

    public IEnumerable<RuntimeCharacter> GetAllCharacters()
    {
        return runtimeCharacters.Values;
    }

    public RuntimeCharacter GetRandomCharacter()
    {
        if (runtimeCharacters.Count == 0)
            return null;

        List<RuntimeCharacter> characters = runtimeCharacters.Values.ToList();

        return characters[Random.Range(0, characters.Count)];
    }

    // Save

    public RuntimeCharacterManagerSaveData CreateSaveData()
    {
        RuntimeCharacterManagerSaveData data = new RuntimeCharacterManagerSaveData();

        foreach (RuntimeCharacter character in runtimeCharacters.Values)
            data.characters.Add(character.CreateSaveData());

        foreach (Character character in lockedCharacters)
            data.lockedCharacterIds.Add(character.id);

        data.additionalCharacterIds.AddRange(primalAdditionalCharacterIds);

        return data;
    }

    public void RestoreSaveData(RuntimeCharacterManagerSaveData data, CharacterDatabase database = null)
    {
        characterDatabase = database == null ? characterDatabase : database;

        runtimeCharacters.Clear();
        lockedCharacters.Clear();
        primalAdditionalCharacterIds.Clear();

        foreach (RuntimeCharacterSaveData characterData in data.characters)
        {
            Character original = characterDatabase.GetCharacter(characterData.characterId);

            if (original == null)
            {
                Debug.LogWarning($"캐릭터를 찾을 수 없습니다. ID: {characterData.characterId}");
                continue;
            }

            RuntimeCharacter runtime = new RuntimeCharacter(original);
            runtime.RestoreStats(characterData.stats);

            runtimeCharacters.Add(original.id, runtime);
        }

        foreach (int id in data.lockedCharacterIds)
        {
            Character character = characterDatabase.GetCharacter(id);

            if (character == null)
            {
                Debug.LogWarning($"잠금 캐릭터를 찾을 수 없습니다. ID: {id}");
                continue;
            }

            lockedCharacters.Add(character);
        }

        primalAdditionalCharacterIds.AddRange(data.additionalCharacterIds);

        AddedRuntimeCharacter = null;

        Debug.Log($"캐릭터 복원 완료 - 활성: {runtimeCharacters.Count}, 잠금: {lockedCharacters.Count}, 추가 대기: {primalAdditionalCharacterIds.Count}");
    }
}
