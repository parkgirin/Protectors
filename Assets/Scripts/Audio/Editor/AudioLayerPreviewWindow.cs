using UnityEditor;
using UnityEngine;

public sealed class AudioLayerPreviewWindow : EditorWindow
{
    private const string LibraryPath = "Assets/Resources/Audio/GameAudioLibrary.asset";
    private const double StartDelay = 0.1d;

    private GameAudioLibrary library;
    private GameObject previewRoot;
    private AudioSource homeSource;
    private AudioSource marsSource;
    private AudioSource jupiterSource;
    private AudioSource saturnSource;
    private AudioSource sfxSource;
    private bool homeEnabled;
    private bool marsEnabled = true;
    private bool jupiterEnabled;
    private bool saturnEnabled;
    private float musicVolume = 1f;
    private float marsVolume = 1f;
    private float jupiterVolume = 1f;
    private float saturnVolume = 1f;
    private AudioClip previewSfx;
    private float previewSfxVolume = 0.18f;
    private float sustainFadeSeconds = 0.5f;
    private bool sustainPreviewEnabled;
    private bool previewing;
    private double previewStartedAt;
    private double lastEditorUpdateAt;
    private string lastError;

    [MenuItem("Tools/Protectors/오디오 레이어 미리듣기")]
    private static void OpenWindow()
    {
        AudioLayerPreviewWindow window = GetWindow<AudioLayerPreviewWindow>();
        window.titleContent = new GUIContent("오디오 레이어");
        window.minSize = new Vector2(500f, 520f);
        window.Show();
    }

    private void OnEnable()
    {
        library = AssetDatabase.LoadAssetAtPath<GameAudioLibrary>(LibraryPath);
        lastEditorUpdateAt = EditorApplication.timeSinceStartup;
        EditorApplication.update += EditorUpdate;
    }

    private void OnDisable()
    {
        EditorApplication.update -= EditorUpdate;
        DestroyPreviewSources();
    }

    private void OnGUI()
    {
        EditorGUILayout.Space(8f);
        EditorGUILayout.LabelField("BGM + 효과음 미리듣기", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "BGM 스템과 선택한 효과음을 Editor 전용 AudioSource에서 함께 재생합니다. " +
            "범위공격 미리듣기는 하나의 루프를 페이드 인·아웃하므로 여러 공격이 겹치는 상황도 확인할 수 있습니다.",
            MessageType.Info);

        if (library == null)
        {
            EditorGUILayout.HelpBox($"오디오 라이브러리를 찾지 못했습니다.\n{LibraryPath}", MessageType.Error);
            if (GUILayout.Button("다시 불러오기")) ReloadLibrary();
            return;
        }

        using (new EditorGUI.DisabledScope(true))
        {
            EditorGUILayout.ObjectField("Hyper C · 홈", library.homeMusic, typeof(AudioClip), false);
            EditorGUILayout.ObjectField("Hyper E · 스테이지 기본", library.stageBaseMusic, typeof(AudioClip), false);
            EditorGUILayout.ObjectField("Hyper B1 · Jupiter", library.jupiterMusicLayer, typeof(AudioClip), false);
            EditorGUILayout.ObjectField("Hyper A · Saturn", library.saturnMusicLayer, typeof(AudioClip), false);
        }

        EditorGUILayout.Space(8f);
        EditorGUI.BeginChangeCheck();
        musicVolume = EditorGUILayout.Slider("BGM 전체 볼륨", musicVolume, 0f, 1f);
        homeEnabled = EditorGUILayout.ToggleLeft("Hyper C · 홈 ON", homeEnabled);
        marsEnabled = EditorGUILayout.ToggleLeft("Hyper E · 스테이지 기본 ON", marsEnabled);
        if (marsEnabled) marsVolume = EditorGUILayout.Slider("Hyper E 볼륨", marsVolume, 0f, 1f);
        jupiterEnabled = EditorGUILayout.ToggleLeft("Hyper B1 · Jupiter ON", jupiterEnabled);
        if (jupiterEnabled) jupiterVolume = EditorGUILayout.Slider("Hyper B1 볼륨", jupiterVolume, 0f, 1f);
        saturnEnabled = EditorGUILayout.ToggleLeft("Hyper A · Saturn ON", saturnEnabled);
        if (saturnEnabled) saturnVolume = EditorGUILayout.Slider("Hyper A 볼륨", saturnVolume, 0f, 1f);
        if (EditorGUI.EndChangeCheck()) ApplyLayerVolumes();

        EditorGUILayout.Space(6f);
        using (new EditorGUILayout.HorizontalScope())
        {
            GUI.backgroundColor = new Color(0.45f, 0.9f, 0.65f);
            if (GUILayout.Button("▶ 동기 재생", GUILayout.Height(38f))) StartPreview();
            GUI.backgroundColor = new Color(1f, 0.55f, 0.5f);
            if (GUILayout.Button("■ 정지", GUILayout.Height(38f))) StopPreview();
            GUI.backgroundColor = Color.white;
        }

        DrawSfxPreviewControls();

        EditorGUILayout.Space(8f);
        string description = BuildDescription();
        string time = previewing ? $"  {EditorApplication.timeSinceStartup - previewStartedAt:0.0}초" : string.Empty;
        EditorGUILayout.LabelField($"현재: {(previewing ? description : "정지됨")}{time}");
        if (!string.IsNullOrEmpty(lastError))
            EditorGUILayout.HelpBox(lastError, MessageType.Error);
    }

    private void DrawSfxPreviewControls()
    {
        EditorGUILayout.Space(12f);
        EditorGUILayout.LabelField("효과음 비교", EditorStyles.boldLabel);
        previewSfx = (AudioClip)EditorGUILayout.ObjectField("효과음 클립", previewSfx, typeof(AudioClip), false);
        previewSfxVolume = EditorGUILayout.Slider("효과음 볼륨", previewSfxVolume, 0f, 1f);
        sustainFadeSeconds = EditorGUILayout.Slider("범위공격 페이드", sustainFadeSeconds, 0.05f, 2f);
        EditorGUILayout.HelpBox(
            "1회 재생은 UI·발사음 비교용입니다. 범위공격은 선택한 클립을 하나만 루프하며, " +
            "ON이면 페이드 인, OFF이면 페이드 아웃합니다.",
            MessageType.None);

        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("▶ 효과음 1회", GUILayout.Height(30f))) PlayPreviewSfxOnce();

            GUI.backgroundColor = sustainPreviewEnabled ? new Color(1f, 0.75f, 0.35f) : new Color(0.45f, 0.8f, 1f);
            string sustainLabel = sustainPreviewEnabled ? "범위공격 OFF" : "범위공격 ON";
            if (GUILayout.Button(sustainLabel, GUILayout.Height(30f))) SetSustainPreview(!sustainPreviewEnabled);
            GUI.backgroundColor = Color.white;
        }
    }

    private void ReloadLibrary()
    {
        library = AssetDatabase.LoadAssetAtPath<GameAudioLibrary>(LibraryPath);
        if (previewing) StartPreview();
    }

    private void StartPreview()
    {
        lastError = null;
        StopPreview();

        if (library == null ||
            (library.homeMusic == null && library.stageBaseMusic == null &&
             library.jupiterMusicLayer == null && library.saturnMusicLayer == null))
        {
            lastError = "GameAudioLibrary에 재생할 BGM 클립이 없습니다.";
            return;
        }

        CreatePreviewSources();
        homeSource.clip = library.homeMusic;
        marsSource.clip = library.stageBaseMusic;
        jupiterSource.clip = library.jupiterMusicLayer;
        saturnSource.clip = library.saturnMusicLayer;
        ApplyLayerVolumes();

        double scheduledTime = AudioSettings.dspTime + StartDelay;
        if (homeSource.clip != null) homeSource.PlayScheduled(scheduledTime);
        if (marsSource.clip != null) marsSource.PlayScheduled(scheduledTime);
        if (jupiterSource.clip != null) jupiterSource.PlayScheduled(scheduledTime);
        if (saturnSource.clip != null) saturnSource.PlayScheduled(scheduledTime);
        previewing = true;
        previewStartedAt = EditorApplication.timeSinceStartup + StartDelay;
        EditorApplication.QueuePlayerLoopUpdate();
        Repaint();
    }

    private void CreatePreviewSources()
    {
        if (previewRoot != null) return;
        previewRoot = EditorUtility.CreateGameObjectWithHideFlags(
            "Protectors Audio Layer Preview",
            HideFlags.HideAndDontSave,
            typeof(AudioSource));
        homeSource = previewRoot.GetComponent<AudioSource>();
        marsSource = previewRoot.AddComponent<AudioSource>();
        jupiterSource = previewRoot.AddComponent<AudioSource>();
        saturnSource = previewRoot.AddComponent<AudioSource>();
        sfxSource = previewRoot.AddComponent<AudioSource>();
        ConfigureSource(homeSource);
        ConfigureSource(marsSource);
        ConfigureSource(jupiterSource);
        ConfigureSource(saturnSource);
        ConfigureSource(sfxSource);
    }

    private static void ConfigureSource(AudioSource source)
    {
        source.playOnAwake = false;
        source.loop = true;
        source.spatialBlend = 0f;
        source.hideFlags = HideFlags.HideAndDontSave;
    }

    private void ApplyLayerVolumes()
    {
        if (homeSource == null) return;
        homeSource.volume = homeEnabled ? musicVolume : 0f;
        marsSource.volume = marsEnabled ? musicVolume * marsVolume : 0f;
        jupiterSource.volume = jupiterEnabled ? musicVolume * jupiterVolume : 0f;
        saturnSource.volume = saturnEnabled ? musicVolume * saturnVolume : 0f;
        Repaint();
    }

    private void PlayPreviewSfxOnce()
    {
        if (!EnsurePreviewSfx()) return;
        if (!previewing) StartPreview();

        sustainPreviewEnabled = false;
        sfxSource.Stop();
        sfxSource.clip = previewSfx;
        sfxSource.loop = false;
        sfxSource.volume = previewSfxVolume;
        if (previewing) sfxSource.Play();
        Repaint();
    }

    private void SetSustainPreview(bool enabled)
    {
        if (enabled && !EnsurePreviewSfx()) return;
        if (!previewing) StartPreview();

        sustainPreviewEnabled = enabled;
        if (enabled)
        {
            sfxSource.Stop();
            sfxSource.clip = previewSfx;
            sfxSource.loop = true;
            sfxSource.volume = 0f;
            sfxSource.Play();
        }

        Repaint();
    }

    private bool EnsurePreviewSfx()
    {
        if (previewSfx != null) return true;
        lastError = "비교할 효과음 클립을 선택하세요.";
        return false;
    }

    private void StopPreview()
    {
        if (homeSource != null) homeSource.Stop();
        if (marsSource != null) marsSource.Stop();
        if (jupiterSource != null) jupiterSource.Stop();
        if (saturnSource != null) saturnSource.Stop();
        if (sfxSource != null) sfxSource.Stop();
        sustainPreviewEnabled = false;
        previewing = false;
        Repaint();
    }

    private void DestroyPreviewSources()
    {
        StopPreview();
        if (previewRoot != null) DestroyImmediate(previewRoot);
        previewRoot = null;
        homeSource = null;
        marsSource = null;
        jupiterSource = null;
        saturnSource = null;
        sfxSource = null;
    }

    private string BuildDescription()
    {
        string result = string.Empty;
        if (homeEnabled) result = "HYPER C";
        if (marsEnabled) result += (result.Length > 0 ? " + " : string.Empty) + "HYPER E";
        if (jupiterEnabled) result += (result.Length > 0 ? " + " : string.Empty) + "JUPITER";
        if (saturnEnabled) result += (result.Length > 0 ? " + " : string.Empty) + "SATURN";
        if (sustainPreviewEnabled) result += (result.Length > 0 ? " + " : string.Empty) + "범위공격";
        return result.Length > 0 ? result : "BGM 모두 OFF";
    }

    private void EditorUpdate()
    {
        double now = EditorApplication.timeSinceStartup;
        float deltaTime = (float)(now - lastEditorUpdateAt);
        lastEditorUpdateAt = now;

        UpdateSustainFade(deltaTime);
        if (!previewing) return;
        EditorApplication.QueuePlayerLoopUpdate();
        Repaint();
    }

    private void UpdateSustainFade(float deltaTime)
    {
        if (sfxSource == null || !sfxSource.loop) return;

        float targetVolume = sustainPreviewEnabled ? previewSfxVolume : 0f;
        float step = sustainFadeSeconds <= 0f ? 1f : deltaTime / sustainFadeSeconds;
        sfxSource.volume = Mathf.MoveTowards(sfxSource.volume, targetVolume, step);
        if (!sustainPreviewEnabled && sfxSource.isPlaying && sfxSource.volume <= 0.001f)
            sfxSource.Stop();
    }
}
