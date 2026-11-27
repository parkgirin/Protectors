using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[DefaultExecutionOrder(-1000)]
public sealed class AudioManager : MonoBehaviour
{
    public const string MasterVolumeKey = "Audio.MasterVolume";
    public const string MusicVolumeKey = "Audio.MusicVolume";
    public const string SfxVolumeKey = "Audio.SfxVolume";

    private const string LibraryResourcePath = "Audio/GameAudioLibrary";
    private const int SfxVoiceCount = 8;
    private const double ScheduledLeadTime = 0.05d;

    public static AudioManager Instance { get; private set; }
    public bool IsJupiterLayerEnabled => jupiterEnabled;
    public bool IsSaturnLayerEnabled => saturnEnabled;

    private readonly Dictionary<GameSfx, SoundEffectDefinition> effects =
        new Dictionary<GameSfx, SoundEffectDefinition>();
    private readonly Dictionary<GameSfx, float> lastPlayTimes =
        new Dictionary<GameSfx, float>();
    private readonly List<AudioSource> sfxSources = new List<AudioSource>();

    private GameAudioLibrary library;
    private AudioSource homeMusicSource;
    private AudioSource stageBaseMusicSource;
    private AudioSource sustainSource;
    private AudioSource jupiterMusicSource;
    private AudioSource saturnMusicSource;
    private Coroutine musicRoutine;
    private Coroutine stagePauseRoutine;
    private Coroutine sustainRoutine;
    private Coroutine jupiterRoutine;
    private Coroutine saturnRoutine;
    private int nextSfxSource;
    private bool jupiterEnabled;
    private bool saturnEnabled;
    private float musicVolume;
    private float sfxVolume;
    private bool isStageScene;
    private bool stageMusicPaused;
    private bool stageSourcesStarted;
    private int attackSustainCount;
    private bool sustainAudible;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null) return;
        GameObject audioObject = new GameObject("AudioManager");
        audioObject.AddComponent<AudioManager>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        library = Resources.Load<GameAudioLibrary>(LibraryResourcePath);
        CreateSources();
        BuildEffectLookup();
        ApplySavedVolumes();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance != this) return;
        SceneManager.sceneLoaded -= OnSceneLoaded;
        Instance = null;
    }

    private void CreateSources()
    {
        homeMusicSource = CreateSource("Music - Home", true);
        stageBaseMusicSource = CreateSource("Music - Stage Base", true);
        sustainSource = CreateSource("SFX - Attack Sustain", true);
        jupiterMusicSource = CreateSource("Music - Jupiter", true);
        saturnMusicSource = CreateSource("Music - Saturn", true);

        for (int i = 0; i < SfxVoiceCount; i++)
            sfxSources.Add(CreateSource($"SFX Voice {i + 1}", false));
    }

    private AudioSource CreateSource(string sourceName, bool loop)
    {
        GameObject sourceObject = new GameObject(sourceName);
        sourceObject.transform.SetParent(transform, false);
        AudioSource source = sourceObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = loop;
        source.spatialBlend = 0f;
        return source;
    }

    private void BuildEffectLookup()
    {
        effects.Clear();
        if (library == null || library.soundEffects == null) return;
        foreach (SoundEffectDefinition effect in library.soundEffects)
            if (effect != null) effects[effect.id] = effect;
    }

    private void ApplySavedVolumes()
    {
        AudioListener.volume = Mathf.Clamp01(PlayerPrefs.GetFloat(MasterVolumeKey, 1f));
        musicVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(MusicVolumeKey, 1f));
        sfxVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(SfxVolumeKey, 1f));
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusicForScene(scene.name, false);
        StartCoroutine(AddButtonSoundsAfterSceneLoad());
    }

    private void Update()
    {
        bool shouldPauseStageMusic = isStageScene && Time.timeScale <= 0f;
        if (shouldPauseStageMusic != stageMusicPaused)
        {
            stageMusicPaused = shouldPauseStageMusic;
            SetStageMusicPaused(stageMusicPaused);
        }
        UpdateAttackSustainState();
    }

    private IEnumerator AddButtonSoundsAfterSceneLoad()
    {
        yield return null;
        foreach (Button button in FindObjectsOfType<Button>(true))
        {
            button.onClick.AddListener(() => PlaySfx(GameSfx.UiConfirm));
            if (button.GetComponent<DisabledButtonSfx>() == null)
                button.gameObject.AddComponent<DisabledButtonSfx>();
        }
    }

    public void PlayMusicForScene(string sceneName, bool immediate = false)
    {
        if (library == null) return;
        bool isStage = sceneName == "Stage";
        isStageScene = isStage;
        stageMusicPaused = isStage && Time.timeScale <= 0f;
        if (!isStage) ResetAttackSustain();
        AudioClip targetHome = library.homeMusic;
        AudioClip targetBase = isStage ? library.stageBaseMusic : null;
        AudioClip targetJupiter = isStage ? library.jupiterMusicLayer : null;
        AudioClip targetSaturn = isStage ? library.saturnMusicLayer : null;

        if (musicRoutine != null) StopCoroutine(musicRoutine);
        musicRoutine = StartCoroutine(SwitchMusic(
            targetHome, targetBase, targetJupiter, targetSaturn,
            immediate ? 0f : library.musicFadeSeconds));
    }

    private IEnumerator SwitchMusic(
        AudioClip homeClip, AudioClip baseClip, AudioClip jupiterClip, AudioClip saturnClip, float duration)
    {
        bool keepHomeMusic = homeClip != null &&
                             homeMusicSource.clip == homeClip &&
                             homeMusicSource.isPlaying;
        if (keepHomeMusic)
            yield return FadeMusic(homeMusicSource.volume, 0f, 0f, 0f, duration);
        else
            yield return FadeAllMusic(0f, duration);

        if (keepHomeMusic) StopStageMusicSources();
        else StopMusicSources();

        if (!keepHomeMusic) homeMusicSource.clip = homeClip;
        stageBaseMusicSource.clip = baseClip;
        jupiterMusicSource.clip = jupiterClip;
        saturnMusicSource.clip = saturnClip;
        // StageManager opens the first upgrade choice during Start, after sceneLoaded.
        // Re-check here because this coroutine may have spent the scene fade waiting.
        stageMusicPaused = isStageScene && Time.timeScale <= 0f;
        homeMusicSource.volume = homeClip != null ? musicVolume : 0f;
        stageBaseMusicSource.volume = GetStageBaseMusicVolume(baseClip);
        jupiterMusicSource.volume = jupiterClip != null && jupiterEnabled ? musicVolume : 0f;
        saturnMusicSource.volume = saturnClip != null && saturnEnabled ? musicVolume : 0f;

        double startTime = AudioSettings.dspTime + ScheduledLeadTime;
        if (!keepHomeMusic) PlayScheduled(homeMusicSource, startTime);
        if (!stageMusicPaused) StartStageMusicSources(startTime);

        float homeTarget = homeClip != null ? musicVolume : 0f;
        float baseTarget = stageMusicPaused ? 0f : GetStageBaseMusicVolume(baseClip);
        float jupiterTarget = !stageMusicPaused && jupiterClip != null && jupiterEnabled ? musicVolume : 0f;
        float saturnTarget = !stageMusicPaused && saturnClip != null && saturnEnabled ? musicVolume : 0f;
        homeMusicSource.volume = !keepHomeMusic && duration > 0f ? 0f : homeTarget;
        stageBaseMusicSource.volume = duration > 0f ? 0f : baseTarget;
        jupiterMusicSource.volume = duration > 0f ? 0f : jupiterTarget;
        saturnMusicSource.volume = duration > 0f ? 0f : saturnTarget;
        yield return FadeMusic(homeTarget, baseTarget, jupiterTarget, saturnTarget, duration);
        musicRoutine = null;
    }

    private static void PlayScheduled(AudioSource source, double startTime)
    {
        if (source.clip != null) source.PlayScheduled(startTime);
    }

    private float GetStageBaseMusicVolume(AudioClip clip)
    {
        if (clip == null) return 0f;
        float mix = library != null && clip == library.stageBaseMusic
            ? library.stageBaseMusicVolume
            : 1f;
        return musicVolume * Mathf.Clamp01(mix);
    }

    private IEnumerator FadeAllMusic(float target, float duration)
    {
        yield return FadeMusic(target, target, target, target, duration);
    }

    private IEnumerator FadeMusic(
        float homeTarget, float baseTarget, float jupiterTarget, float saturnTarget, float duration)
    {
        float homeStart = homeMusicSource.volume;
        float baseStart = stageBaseMusicSource.volume;
        float jupiterStart = jupiterMusicSource.volume;
        float saturnStart = saturnMusicSource.volume;
        if (duration <= 0f)
        {
            homeMusicSource.volume = homeTarget;
            stageBaseMusicSource.volume = baseTarget;
            jupiterMusicSource.volume = jupiterTarget;
            saturnMusicSource.volume = saturnTarget;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            homeMusicSource.volume = Mathf.Lerp(homeStart, homeTarget, t);
            stageBaseMusicSource.volume = Mathf.Lerp(baseStart, baseTarget, t);
            jupiterMusicSource.volume = Mathf.Lerp(jupiterStart, jupiterTarget, t);
            saturnMusicSource.volume = Mathf.Lerp(saturnStart, saturnTarget, t);
            yield return null;
        }
    }

    private void StopMusicSources()
    {
        homeMusicSource.Stop();
        StopStageMusicSources();
    }

    private void StopStageMusicSources()
    {
        stageBaseMusicSource.Stop();
        jupiterMusicSource.Stop();
        saturnMusicSource.Stop();
        stageSourcesStarted = false;
    }

    private void SetStageMusicPaused(bool paused)
    {
        if (stagePauseRoutine != null) StopCoroutine(stagePauseRoutine);
        stagePauseRoutine = StartCoroutine(FadeStageMusicForPause(paused));
    }

    private IEnumerator FadeStageMusicForPause(bool paused)
    {
        if (paused)
        {
            yield return FadeStageMusic(0f, 0f, 0f);
            if (stageSourcesStarted)
            {
                stageBaseMusicSource.Pause();
                jupiterMusicSource.Pause();
                saturnMusicSource.Pause();
            }
        }
        else
        {
            if (!stageSourcesStarted)
                StartStageMusicSources(AudioSettings.dspTime + ScheduledLeadTime);
            else
            {
                stageBaseMusicSource.UnPause();
                jupiterMusicSource.UnPause();
                saturnMusicSource.UnPause();
            }

            float baseTarget = GetStageBaseMusicVolume(stageBaseMusicSource.clip);
            float jupiterTarget = jupiterMusicSource.clip != null && jupiterEnabled ? musicVolume : 0f;
            float saturnTarget = saturnMusicSource.clip != null && saturnEnabled ? musicVolume : 0f;
            yield return FadeStageMusic(baseTarget, jupiterTarget, saturnTarget);
        }
        stagePauseRoutine = null;
    }

    private void StartStageMusicSources(double startTime)
    {
        PlayScheduled(stageBaseMusicSource, startTime);
        PlayScheduled(jupiterMusicSource, startTime);
        PlayScheduled(saturnMusicSource, startTime);
        stageSourcesStarted = true;
    }

    private IEnumerator FadeStageMusic(float baseTarget, float jupiterTarget, float saturnTarget)
    {
        float duration = library != null ? library.layerFadeSeconds : 0f;
        float baseStart = stageBaseMusicSource.volume;
        float jupiterStart = jupiterMusicSource.volume;
        float saturnStart = saturnMusicSource.volume;
        if (duration <= 0f)
        {
            stageBaseMusicSource.volume = baseTarget;
            jupiterMusicSource.volume = jupiterTarget;
            saturnMusicSource.volume = saturnTarget;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            stageBaseMusicSource.volume = Mathf.Lerp(baseStart, baseTarget, t);
            jupiterMusicSource.volume = Mathf.Lerp(jupiterStart, jupiterTarget, t);
            saturnMusicSource.volume = Mathf.Lerp(saturnStart, saturnTarget, t);
            yield return null;
        }
    }

    public void RegisterAttackSustain()
    {
        attackSustainCount++;
        UpdateAttackSustainState();
    }

    public void UnregisterAttackSustain()
    {
        attackSustainCount = Mathf.Max(0, attackSustainCount - 1);
        UpdateAttackSustainState();
    }

    private void ResetAttackSustain()
    {
        attackSustainCount = 0;
        sustainAudible = false;
        if (sustainRoutine != null) StopCoroutine(sustainRoutine);
        sustainRoutine = null;
        sustainSource.Stop();
    }

    private void UpdateAttackSustainState()
    {
        bool shouldBeAudible = isStageScene && Time.timeScale > 0f && attackSustainCount > 0;
        if (shouldBeAudible == sustainAudible) return;

        sustainAudible = shouldBeAudible;
        if (sustainRoutine != null) StopCoroutine(sustainRoutine);
        if (shouldBeAudible)
        {
            if (!effects.TryGetValue(GameSfx.AttackSustain, out SoundEffectDefinition effect) ||
                effect.clips == null || effect.clips.Length == 0)
                return;
            AudioClip clip = effect.clips[Random.Range(0, effect.clips.Length)];
            if (clip == null) return;
            sustainSource.clip = clip;
            sustainSource.volume = 0f;
            sustainSource.pitch = 1f;
            sustainSource.Play();
            sustainRoutine = StartCoroutine(FadeAttackSustain(Mathf.Clamp01(effect.volume) * sfxVolume, false));
        }
        else if (sustainSource.isPlaying)
            sustainRoutine = StartCoroutine(FadeAttackSustain(0f, true));
    }

    private IEnumerator FadeAttackSustain(float targetVolume, bool stopAfterFade)
    {
        float duration = library != null ? library.layerFadeSeconds : 0f;
        float startVolume = sustainSource.volume;
        if (duration <= 0f) sustainSource.volume = targetVolume;
        else
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                sustainSource.volume = Mathf.Lerp(startVolume, targetVolume, Mathf.Clamp01(elapsed / duration));
                yield return null;
            }
        }
        sustainSource.volume = targetVolume;
        if (stopAfterFade) sustainSource.Stop();
        sustainRoutine = null;
    }

    public void SetCharacterLayer(string characterName, bool enabled)
    {
        if (string.IsNullOrWhiteSpace(characterName)) return;
        if (characterName.Equals("Jupiter", System.StringComparison.OrdinalIgnoreCase))
            SetJupiterLayer(enabled);
        else if (characterName.Equals("Saturn", System.StringComparison.OrdinalIgnoreCase))
            SetSaturnLayer(enabled);
    }

    public void SetJupiterLayer(bool enabled)
    {
        jupiterEnabled = enabled;
        if (jupiterRoutine != null) StopCoroutine(jupiterRoutine);
        float target = enabled && jupiterMusicSource.clip != null ? musicVolume : 0f;
        jupiterRoutine = StartCoroutine(FadeSingleSource(jupiterMusicSource, target));
    }

    public void SetSaturnLayer(bool enabled)
    {
        saturnEnabled = enabled;
        if (saturnRoutine != null) StopCoroutine(saturnRoutine);
        float target = enabled && saturnMusicSource.clip != null ? musicVolume : 0f;
        saturnRoutine = StartCoroutine(FadeSingleSource(saturnMusicSource, target));
    }

    private IEnumerator FadeSingleSource(AudioSource source, float target)
    {
        float duration = library != null ? library.layerFadeSeconds : 0f;
        float start = source.volume;
        if (duration <= 0f)
        {
            source.volume = target;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            source.volume = Mathf.Lerp(start, target, Mathf.Clamp01(elapsed / duration));
            yield return null;
        }
        source.volume = target;
    }

    public void PlaySfx(GameSfx id, float pitchMultiplier = 1f, float minimumIntervalOverride = -1f)
    {
        if (!effects.TryGetValue(id, out SoundEffectDefinition effect) ||
            effect.clips == null || effect.clips.Length == 0) return;

        float now = Time.unscaledTime;
        float minimumInterval = minimumIntervalOverride >= 0f
            ? minimumIntervalOverride
            : effect.minimumInterval;
        if (lastPlayTimes.TryGetValue(id, out float lastTime) && now - lastTime < minimumInterval) return;

        AudioClip clip = effect.clips[Random.Range(0, effect.clips.Length)];
        if (clip == null) return;
        lastPlayTimes[id] = now;

        AudioSource source = GetSfxSource();
        source.clip = clip;
        source.volume = Mathf.Clamp01(effect.volume) * sfxVolume;
        source.pitch = Mathf.Clamp(
            (1f + Random.Range(-effect.pitchVariation, effect.pitchVariation)) * pitchMultiplier,
            0.1f, 3f);
        source.Play();
    }

    private AudioSource GetSfxSource()
    {
        foreach (AudioSource source in sfxSources)
            if (!source.isPlaying) return source;
        AudioSource fallback = sfxSources[nextSfxSource];
        nextSfxSource = (nextSfxSource + 1) % sfxSources.Count;
        return fallback;
    }

    public void SetMasterVolume(float value)
    {
        value = Mathf.Clamp01(value);
        AudioListener.volume = value;
        SaveVolume(MasterVolumeKey, value);
    }

    public void SetMusicVolume(float value)
    {
        musicVolume = Mathf.Clamp01(value);
        homeMusicSource.volume = homeMusicSource.clip != null ? musicVolume : 0f;
        stageBaseMusicSource.volume = GetStageBaseMusicVolume(stageBaseMusicSource.clip);
        jupiterMusicSource.volume = jupiterMusicSource.clip != null && jupiterEnabled ? musicVolume : 0f;
        saturnMusicSource.volume = saturnMusicSource.clip != null && saturnEnabled ? musicVolume : 0f;
        SaveVolume(MusicVolumeKey, musicVolume);
    }

    public void SetSfxVolume(float value)
    {
        sfxVolume = Mathf.Clamp01(value);
        if (sustainAudible && sustainSource.isPlaying)
        {
            if (sustainRoutine != null) StopCoroutine(sustainRoutine);
            float target = effects.TryGetValue(GameSfx.AttackSustain, out SoundEffectDefinition effect)
                ? Mathf.Clamp01(effect.volume) * sfxVolume
                : 0f;
            sustainRoutine = StartCoroutine(FadeAttackSustain(target, false));
        }
        SaveVolume(SfxVolumeKey, sfxVolume);
    }

    private static void SaveVolume(string key, float value)
    {
        PlayerPrefs.SetFloat(key, value);
        PlayerPrefs.Save();
    }
}
