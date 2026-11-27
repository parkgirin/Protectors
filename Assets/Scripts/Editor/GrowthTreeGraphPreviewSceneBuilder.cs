using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>임시 성장 트리 검증 씬을 생성하고 곧바로 연다.</summary>
public static class GrowthTreeGraphPreviewSceneBuilder
{
    private const string ScenePath = "Assets/Scenes/TempGrowthTree.unity";
    private const string ArtilleryPath = "Assets/AttackAssets/M/Artillery.asset";

    [MenuItem("Tools/Protectors/성장 트리/임시 그래프 씬 열기")]
    public static void CreateAndOpen()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        GameObject preview = new GameObject("Growth Tree Graph Preview");
        GrowthTreeGraphPreview graph = preview.AddComponent<GrowthTreeGraphPreview>();
        SerializedObject serializedGraph = new SerializedObject(graph);
        serializedGraph.FindProperty("attackData").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AttackDataSO>(ArtilleryPath);
        serializedGraph.FindProperty("title").stringValue = "포격 성장 트리 · 임시 검증";
        serializedGraph.ApplyModifiedPropertiesWithoutUndo();

        GameObject cameraObject = new GameObject("Main Camera");
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.025f, 0.043f, 0.075f);
        cameraObject.tag = "MainCamera";

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
    }
}
