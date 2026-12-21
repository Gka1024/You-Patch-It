using System;

[Serializable]
public class GameSettings
{
    [Serializable]
    public class AudioSettings
    {
        public float masterVolume = 1f;
        public float bgmVolume = 1f;
        public float sfxVolume = 1f;
        public float uiVolume = 1f;

        public bool isMuted = false;
    }

    [Serializable]
    public class DisplaySettings
    {
        public int resolutionWidth = 1920;
        public int resolutionHeight = 1080;

        public bool isFullScreen = true;
    }

    public AudioSettings audio = new();
    public DisplaySettings display = new();
}