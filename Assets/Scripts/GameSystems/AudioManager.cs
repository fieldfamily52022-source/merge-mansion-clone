using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    private static AudioManager _instance;
    public static AudioManager Instance => _instance;

    [System.Serializable]
    public class AudioClipReference
    {
        public string key;
        public AudioClip clip;
    }

    [SerializeField] private List<AudioClipReference> musicClips = new();
    [SerializeField] private List<AudioClipReference> sfxClips = new();
    [SerializeField] private float fadeDuration = 1.5f;
    [SerializeField] private int audioSourcePoolSize = 10;

    private AudioSource musicSource;
    private AudioSource sfxSource;
    private Queue<AudioSource> audioSourcePool;
    private Dictionary<string, AudioClip> musicLibrary = new();
    private Dictionary<string, AudioClip> sfxLibrary = new();

    private float masterVolume = 1f;
    private float musicVolume = 1f;
    private float sfxVolume = 1f;
    private bool musicMuted = false;
    private bool sfxMuted = false;

    private const string MASTER_VOLUME_KEY = "AudioManager_MasterVolume";
    private const string MUSIC_VOLUME_KEY = "AudioManager_MusicVolume";
    private const string SFX_VOLUME_KEY = "AudioManager_SFXVolume";
    private const string MUSIC_MUTED_KEY = "AudioManager_MusicMuted";
    private const string SFX_MUTED_KEY = "AudioManager_SFXMuted";

    public delegate void VolumeChangedDelegate(float volume);
    public event VolumeChangedDelegate OnMasterVolumeChanged;
    public event VolumeChangedDelegate OnMusicVolumeChanged;
    public event VolumeChangedDelegate OnSFXVolumeChanged;

    public delegate void MuteChangedDelegate(bool muted);
    public event MuteChangedDelegate OnMusicMuteChanged;
    public event MuteChangedDelegate OnSFXMuteChanged;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
        Initialize();
    }

    private void Initialize()
    {
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.priority = 0;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.loop = false;
        sfxSource.priority = 128;

        audioSourcePool = new Queue<AudioSource>(audioSourcePoolSize);
        for (int i = 0; i < audioSourcePoolSize; i++)
        {
            AudioSource pooledSource = gameObject.AddComponent<AudioSource>();
            pooledSource.loop = false;
            pooledSource.priority = 64;
            pooledSource.enabled = false;
            audioSourcePool.Enqueue(pooledSource);
        }

        foreach (var clipRef in musicClips)
            musicLibrary[clipRef.key] = clipRef.clip;

        foreach (var clipRef in sfxClips)
            sfxLibrary[clipRef.key] = clipRef.clip;

        LoadVolumePreferences();
        ApplyVolumeSettings();
    }

    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
        ApplyVolumeSettings();
        PlayerPrefs.SetFloat(MASTER_VOLUME_KEY, masterVolume);
        OnMasterVolumeChanged?.Invoke(masterVolume);
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        ApplyVolumeSettings();
        PlayerPrefs.SetFloat(MUSIC_VOLUME_KEY, musicVolume);
        OnMusicVolumeChanged?.Invoke(musicVolume);
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        ApplyVolumeSettings();
        PlayerPrefs.SetFloat(SFX_VOLUME_KEY, sfxVolume);
        OnSFXVolumeChanged?.Invoke(sfxVolume);
    }

    public float GetMasterVolume() => masterVolume;
    public float GetMusicVolume() => musicVolume;
    public float GetSFXVolume() => sfxVolume;

    private void ApplyVolumeSettings()
    {
        float effectiveMusicVolume = musicMuted ? 0 : musicVolume * masterVolume;
        float effectiveSFXVolume = sfxMuted ? 0 : sfxVolume * masterVolume;

        musicSource.volume = effectiveMusicVolume;
        sfxSource.volume = effectiveSFXVolume;

        foreach (var source in audioSourcePool)
            if (source.enabled)
                source.volume = effectiveSFXVolume;
    }

    public void SetMusicMuted(bool muted)
    {
        musicMuted = muted;
        ApplyVolumeSettings();
        PlayerPrefs.SetInt(MUSIC_MUTED_KEY, muted ? 1 : 0);
        OnMusicMuteChanged?.Invoke(muted);
    }

    public void SetSFXMuted(bool muted)
    {
        sfxMuted = muted;
        ApplyVolumeSettings();
        PlayerPrefs.SetInt(SFX_MUTED_KEY, muted ? 1 : 0);
        OnSFXMuteChanged?.Invoke(muted);
    }

    public void MuteAll()
    {
        SetMusicMuted(true);
        SetSFXMuted(true);
    }

    public void UnmuteAll()
    {
        SetMusicMuted(false);
        SetSFXMuted(false);
    }

    public bool IsMusicMuted() => musicMuted;
    public bool IsSFXMuted() => sfxMuted;

    public void PlayMusic(string clipKey, float duration = 1.5f)
    {
        if (!musicLibrary.TryGetValue(clipKey, out AudioClip clip))
        {
            Debug.LogWarning($"Music clip not found: {clipKey}");
            return;
        }

        if (musicSource.isPlaying)
        {
            StartCoroutine(CrossfadeMusic(clip, duration));
        }
        else
        {
            musicSource.clip = clip;
            musicSource.Play();
        }
    }

    public void StopMusic(float duration = 1.5f)
    {
        StartCoroutine(FadeOutMusic(duration));
    }

    private IEnumerator CrossfadeMusic(AudioClip nextClip, float duration)
    {
        yield return StartCoroutine(FadeOutMusic(duration * 0.5f));
        musicSource.clip = nextClip;
        musicSource.Play();
        yield return StartCoroutine(FadeInMusic(duration * 0.5f));
    }

    private IEnumerator FadeInMusic(float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            musicSource.volume = Mathf.Lerp(0, musicVolume * masterVolume, elapsed / duration);
            yield return null;
        }
        musicSource.volume = musicVolume * masterVolume;
    }

    private IEnumerator FadeOutMusic(float duration)
    {
        float elapsed = 0f;
        float startVolume = musicSource.volume;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            musicSource.volume = Mathf.Lerp(startVolume, 0, elapsed / duration);
            yield return null;
        }
        musicSource.volume = 0;
        musicSource.Stop();
    }

    public void PlaySFX(string clipKey, float pitch = 1f)
    {
        if (!sfxLibrary.TryGetValue(clipKey, out AudioClip clip))
        {
            Debug.LogWarning($"SFX clip not found: {clipKey}");
            return;
        }

        AudioSource source = GetPooledAudioSource();
        source.clip = clip;
        source.pitch = pitch;
        source.volume = (sfxMuted ? 0 : sfxVolume) * masterVolume;
        source.Play();
        StartCoroutine(ReturnSourceToPool(source, clip.length / pitch));
    }

    public void PlayMergeSuccessSound() => PlaySFX("merge_success");
    public void PlayCoinEarnSound() => PlaySFX("coin_earn");
    public void PlayLevelCompleteSound() => PlaySFX("level_complete");
    public void PlayButtonClickSound() => PlaySFX("button_click");
    public void PlayErrorSound() => PlaySFX("error");
    public void PlayGemAcquisitionSound() => PlaySFX("gem_acquisition");
    public void PlayAchievementUnlockSound() => PlaySFX("achievement_unlock");

    private AudioSource GetPooledAudioSource()
    {
        if (audioSourcePool.Count > 0)
        {
            AudioSource source = audioSourcePool.Dequeue();
            source.enabled = true;
            return source;
        }

        AudioSource newSource = gameObject.AddComponent<AudioSource>();
        newSource.loop = false;
        newSource.priority = 64;
        return newSource;
    }

    private IEnumerator ReturnSourceToPool(AudioSource source, float delay)
    {
        yield return new WaitForSeconds(delay + 0.1f);
        source.Stop();
        source.enabled = false;
        audioSourcePool.Enqueue(source);
    }

    private void LoadVolumePreferences()
    {
        masterVolume = PlayerPrefs.GetFloat(MASTER_VOLUME_KEY, 1f);
        musicVolume = PlayerPrefs.GetFloat(MUSIC_VOLUME_KEY, 1f);
        sfxVolume = PlayerPrefs.GetFloat(SFX_VOLUME_KEY, 1f);
        musicMuted = PlayerPrefs.GetInt(MUSIC_MUTED_KEY, 0) == 1;
        sfxMuted = PlayerPrefs.GetInt(SFX_MUTED_KEY, 0) == 1;
    }

    public void SaveVolumePreferences()
    {
        PlayerPrefs.SetFloat(MASTER_VOLUME_KEY, masterVolume);
        PlayerPrefs.SetFloat(MUSIC_VOLUME_KEY, musicVolume);
        PlayerPrefs.SetFloat(SFX_VOLUME_KEY, sfxVolume);
        PlayerPrefs.SetInt(MUSIC_MUTED_KEY, musicMuted ? 1 : 0);
        PlayerPrefs.SetInt(SFX_MUTED_KEY, sfxMuted ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void OnDestroy()
    {
        SaveVolumePreferences();
    }
}
