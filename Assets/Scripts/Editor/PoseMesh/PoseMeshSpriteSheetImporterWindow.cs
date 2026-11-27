using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Imports a Pose Mesh Editor sprite-sheet ZIP into this Unity project.
/// The exporter uses a top-left image origin; Unity sprite rects are converted to bottom-left origin here.
/// </summary>
public sealed class PoseMeshSpriteSheetImporterWindow : EditorWindow
{
    private const string DefaultImportRoot = "Assets/PoseMeshImports";
    private string lastImportPath;

    [MenuItem("Tools/Protectors/Pose Mesh/스프라이트 시트 ZIP 가져오기")]
    public static void Open()
    {
        GetWindow<PoseMeshSpriteSheetImporterWindow>("Pose Mesh 가져오기");
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Pose Mesh 스프라이트 시트", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Pose Mesh Editor의 PNG 스프라이트 시트 + JSON ZIP을 선택합니다. " +
            "PNG는 Multiple Sprite로 슬라이스되고, JSON의 프레임 순서·FPS·loop 설정으로 AnimationClip이 생성됩니다.",
            MessageType.Info);

        using (new EditorGUILayout.HorizontalScope())
        {
            EditorGUILayout.SelectableLabel(
                string.IsNullOrEmpty(lastImportPath) ? "ZIP을 선택하세요" : lastImportPath,
                GUILayout.Height(EditorGUIUtility.singleLineHeight));
            if (GUILayout.Button("선택", GUILayout.Width(72)))
            {
                string path = EditorUtility.OpenFilePanel("Pose Mesh 스프라이트 시트 ZIP", "", "zip");
                if (!string.IsNullOrEmpty(path)) lastImportPath = path;
            }
        }

        EditorGUILayout.Space();
        using (new EditorGUI.DisabledScope(string.IsNullOrEmpty(lastImportPath)))
        {
            if (GUILayout.Button("Assets/PoseMeshImports로 가져오기", GUILayout.Height(30)))
            {
                try
                {
                    string animationPath = PoseMeshSpriteSheetImporter.Import(lastImportPath, DefaultImportRoot);
                    EditorUtility.DisplayDialog("Pose Mesh 가져오기 완료", $"AnimationClip을 만들었습니다.\n{animationPath}", "확인");
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                    EditorUtility.DisplayDialog("Pose Mesh 가져오기 실패", exception.Message, "확인");
                }
            }
        }
    }
}

internal static class PoseMeshSpriteSheetImporter
{
    private const string ExpectedFormat = "pose-mesh-sprite-sheet";

    public static string Import(string archivePath, string importRoot)
    {
        if (!File.Exists(archivePath)) throw new FileNotFoundException("선택한 ZIP 파일을 찾을 수 없습니다.", archivePath);
        EnsureAssetFolder(importRoot);

        using ZipArchive archive = ZipFile.OpenRead(archivePath);
        ZipArchiveEntry metadataEntry = archive.Entries.FirstOrDefault(entry => entry.Name.EndsWith(".json", StringComparison.OrdinalIgnoreCase));
        if (metadataEntry == null) throw new InvalidDataException("ZIP에 Pose Mesh JSON 메타데이터가 없습니다.");

        PoseMeshSpriteSheetMetadata metadata;
        using (StreamReader reader = new StreamReader(metadataEntry.Open(), Encoding.UTF8, true))
        {
            metadata = JsonUtility.FromJson<PoseMeshSpriteSheetMetadata>(reader.ReadToEnd());
        }

        ValidateMetadata(metadata);
        ZipArchiveEntry imageEntry = archive.Entries.FirstOrDefault(entry => entry.FullName == metadata.image);
        if (imageEntry == null) throw new InvalidDataException($"JSON이 가리키는 PNG를 ZIP에서 찾지 못했습니다: {metadata.image}");

        string baseName = SanitizeAssetName(Path.GetFileNameWithoutExtension(archivePath));
        string importDirectory = AssetDatabase.GenerateUniqueAssetPath($"{importRoot}/{baseName}");
        EnsureAssetFolder(importDirectory);

        string imageFileName = Path.GetFileName(metadata.image);
        string imageAssetPath = $"{importDirectory}/{imageFileName}";
        string jsonAssetPath = $"{importDirectory}/{Path.GetFileNameWithoutExtension(imageFileName)}.pose-mesh.json";
        ExtractEntry(imageEntry, ToAbsoluteProjectPath(imageAssetPath));
        WriteEntry(metadataEntry, ToAbsoluteProjectPath(jsonAssetPath));
        AssetDatabase.ImportAsset(imageAssetPath, ImportAssetOptions.ForceSynchronousImport);

        ConfigureSprites(imageAssetPath, metadata, baseName);
        AnimationClip clip = CreateAnimationClip(imageAssetPath, metadata, baseName);
        string animationPath = $"{importDirectory}/{baseName}.anim";
        AssetDatabase.CreateAsset(clip, animationPath);
        AssetDatabase.ImportAsset(jsonAssetPath, ImportAssetOptions.ForceSynchronousImport);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Selection.activeObject = clip;
        EditorGUIUtility.PingObject(clip);
        return animationPath;
    }

    private static void ConfigureSprites(string imageAssetPath, PoseMeshSpriteSheetMetadata metadata, string baseName)
    {
        TextureImporter importer = AssetImporter.GetAtPath(imageAssetPath) as TextureImporter;
        if (importer == null) throw new InvalidOperationException("PNG TextureImporter를 만들 수 없습니다.");

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.filterMode = FilterMode.Bilinear;

        Vector2 pivot = new Vector2(metadata.pivot.x / metadata.cell.width, metadata.pivot.y / metadata.cell.height);
        SpriteMetaData[] spriteData = metadata.frames
            .OrderBy(frame => frame.index)
            .Select(frame => new SpriteMetaData
            {
                name = $"{baseName}_{frame.index:D4}",
                alignment = (int)SpriteAlignment.Custom,
                pivot = pivot,
                rect = new Rect(frame.x, metadata.sheet.height - frame.y - frame.height, frame.width, frame.height),
            })
            .ToArray();

        importer.spritesheet = spriteData;
        importer.SaveAndReimport();
    }

    private static AnimationClip CreateAnimationClip(string imageAssetPath, PoseMeshSpriteSheetMetadata metadata, string baseName)
    {
        Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(imageAssetPath)
            .OfType<Sprite>()
            .ToArray();
        ObjectReferenceKeyframe[] keys = metadata.frames
            .OrderBy(frame => frame.index)
            .Select(frame =>
            {
                Sprite sprite = sprites.FirstOrDefault(candidate => candidate.name == $"{baseName}_{frame.index:D4}");
                if (sprite == null) throw new InvalidOperationException($"프레임 {frame.index} 스프라이트를 찾지 못했습니다.");
                return new ObjectReferenceKeyframe
                {
                    time = frame.index / metadata.fps,
                    value = sprite,
                };
            })
            .ToArray();

        AnimationClip clip = new AnimationClip { frameRate = metadata.fps, name = $"{baseName}_Animation" };
        EditorCurveBinding binding = EditorCurveBinding.PPtrCurve(string.Empty, typeof(SpriteRenderer), "m_Sprite");
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
        SetLoopTime(clip, metadata.playback != null && metadata.playback.mode == "loop");
        return clip;
    }

    private static void SetLoopTime(AnimationClip clip, bool loop)
    {
        SerializedObject serializedClip = new SerializedObject(clip);
        SerializedProperty settings = serializedClip.FindProperty("m_AnimationClipSettings");
        if (settings == null) return;
        settings.FindPropertyRelative("m_LoopTime").boolValue = loop;
        serializedClip.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void ValidateMetadata(PoseMeshSpriteSheetMetadata metadata)
    {
        if (metadata == null || metadata.format != ExpectedFormat) throw new InvalidDataException("Pose Mesh 스프라이트 시트 JSON 형식이 아닙니다.");
        if (metadata.version != 1) throw new InvalidDataException($"지원하지 않는 Pose Mesh JSON 버전입니다: {metadata.version}");
        if (string.IsNullOrWhiteSpace(metadata.image) || metadata.sheet == null || metadata.cell == null || metadata.pivot == null || metadata.frames == null)
            throw new InvalidDataException("필수 이미지·시트·셀·피벗·프레임 정보가 없습니다.");
        if (metadata.fps <= 0 || metadata.sheet.width <= 0 || metadata.sheet.height <= 0 || metadata.cell.width <= 0 || metadata.cell.height <= 0 || metadata.frames.Length == 0)
            throw new InvalidDataException("프레임 크기 또는 FPS 값이 올바르지 않습니다.");
        if (metadata.frames.Any(frame => frame == null || frame.index < 0 || frame.width <= 0 || frame.height <= 0))
            throw new InvalidDataException("유효하지 않은 프레임 정보가 있습니다.");
    }

    private static void EnsureAssetFolder(string assetPath)
    {
        string[] segments = assetPath.Split('/');
        if (segments.Length == 0 || segments[0] != "Assets") throw new ArgumentException("가져오기 폴더는 Assets 아래여야 합니다.", nameof(assetPath));
        string current = "Assets";
        for (int index = 1; index < segments.Length; index++)
        {
            string next = $"{current}/{segments[index]}";
            if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, segments[index]);
            current = next;
        }
    }

    private static string ToAbsoluteProjectPath(string assetPath)
    {
        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        return Path.Combine(projectRoot, assetPath.Replace('/', Path.DirectorySeparatorChar));
    }

    private static void ExtractEntry(ZipArchiveEntry entry, string destinationPath)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(destinationPath));
        using Stream source = entry.Open();
        using FileStream destination = File.Create(destinationPath);
        source.CopyTo(destination);
    }

    private static void WriteEntry(ZipArchiveEntry entry, string destinationPath)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(destinationPath));
        using Stream source = entry.Open();
        using FileStream destination = File.Create(destinationPath);
        source.CopyTo(destination);
    }

    private static string SanitizeAssetName(string value)
    {
        char[] invalidCharacters = Path.GetInvalidFileNameChars();
        string sanitized = new string(value.Select(character => invalidCharacters.Contains(character) ? '-' : character).ToArray()).Trim();
        return string.IsNullOrEmpty(sanitized) ? "PoseMeshAnimation" : sanitized;
    }
}

[Serializable]
internal sealed class PoseMeshSpriteSheetMetadata
{
    public string format;
    public int version;
    public string image;
    public float fps;
    public PoseMeshPlayback playback;
    public PoseMeshSheet sheet;
    public PoseMeshCell cell;
    public PoseMeshPivot pivot;
    public PoseMeshFrame[] frames;
}

[Serializable]
internal sealed class PoseMeshPlayback
{
    public string mode;
}

[Serializable]
internal sealed class PoseMeshSheet
{
    public int width;
    public int height;
}

[Serializable]
internal sealed class PoseMeshCell
{
    public int width;
    public int height;
}

[Serializable]
internal sealed class PoseMeshPivot
{
    public float x;
    public float y;
}

[Serializable]
internal sealed class PoseMeshFrame
{
    public int index;
    public int x;
    public int y;
    public int width;
    public int height;
}
