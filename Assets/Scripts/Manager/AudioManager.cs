using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("BGM")]
    [SerializeField] private AudioClip backGroundMusic;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource uiSource;

    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("Sound Settings")]
    private float masterVolume = 1f;
    private bool isMuted;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        PlayBGM(backGroundMusic);
    }

    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
        ApplyMasterVolume();
    }

    public void SetMuted(bool muted)
    {
        isMuted = muted;
        ApplyMasterVolume();
    }

    private void ApplyMasterVolume()
    {
        SetVolume("MASTER_VOLUME", isMuted ? 0f : masterVolume);
    }

    public void SetBGMVolume(float volume)
    {
        SetVolume("BGM_VOLUME", volume);
    }

    public void SetSFXVolume(float volume)
    {
        SetVolume("SFX_VOLUME", volume);
    }

    public void SetUIVolume(float volume)
    {
        SetVolume("UI_VOLUME", volume);
    }

    private void SetVolume(string parameter, float volume)
    {
        float db = volume > 0.0001f
            ? Mathf.Log10(volume) * 20f
            : -80f;

        audioMixer.SetFloat(parameter, db);
    }

    public void PlayBGM(AudioClip clip)
    {
        if (clip == null || bgmSource.clip == clip)
            return;

        bgmSource.clip = clip;
        bgmSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null)
            return;

        sfxSource.PlayOneShot(clip);
    }

    public void PlayUI(AudioClip clip)
    {
        if (clip == null)
            return;

        uiSource.PlayOneShot(clip);
    }

    public void StopBGM()
    {
        bgmSource.Stop();
    }

    public void ApplySettings(GameSettings.AudioSettings settings)
    {
        masterVolume = settings.masterVolume;
        isMuted = settings.isMuted;

        SetBGMVolume(settings.bgmVolume);
        SetSFXVolume(settings.sfxVolume);
        SetUIVolume(settings.uiVolume);

        ApplyMasterVolume();
    }
}