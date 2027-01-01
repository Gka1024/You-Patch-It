using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AudioList : MonoBehaviour
{
    [SerializeField] private AudioManager audioManager;

    [Header("UI List")]
    [SerializeField] private List<AudioClip> UISoundList;
    private Dictionary<int, AudioClip> UISoundDictonary = new();

    [Header("SFX List")]
    [SerializeField] private List<AudioClip> SFXSoundList;
    private Dictionary<int, AudioClip> SFXSoundDictonary = new();

    [Header("Typing List")]
    [SerializeField] private List<AudioClip> TypeSoundList;
    private Dictionary<int, AudioClip> TypeSoundDictonary = new();


    public Dictionary<int, AudioClip> GetUISoundDictionary()
    {
        for (int i = 0; i < UISoundList.Count; i++)
        {
            UISoundDictonary.Add(i, UISoundList[i]);
        }

        return UISoundDictonary;
    }

    public Dictionary<int, AudioClip> GetSFXSoundDictionary()
    {
        for (int i = 0; i < SFXSoundList.Count; i++)
        {
            SFXSoundDictonary.Add(i, SFXSoundList[i]);
        }

        return SFXSoundDictonary;
    }

    public Dictionary<int, AudioClip> GetTypeSoundDictionary()
    {
        for (int i = 0; i < TypeSoundList.Count; i++)
        {
            TypeSoundDictonary.Add(i, TypeSoundList[i]);
        }

        return TypeSoundDictonary;
    }

}