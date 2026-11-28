using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class AddSpawner
{
    public static string Go()
    {
        var go = GameObject.Find("ImpactVfxSpawner") ?? new GameObject("ImpactVfxSpawner");
        var sp = go.GetComponent<ImpactVfxSpawner>() ?? go.AddComponent<ImpactVfxSpawner>();
        var so = new SerializedObject(sp);
        so.FindProperty("impactPrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/VFX/ImpactVFX.prefab");
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.MarkSceneDirty(go.scene); EditorSceneManager.SaveScene(go.scene);
        return "ok";
    }
}
