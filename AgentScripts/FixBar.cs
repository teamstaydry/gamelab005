using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class FixBar
{
    public static string Go()
    {
        System.IO.Directory.CreateDirectory("Assets/UI");
        var tex = new Texture2D(4, 4);
        var px = new Color[16]; for (int i = 0; i < 16; i++) px[i] = Color.white;
        tex.SetPixels(px); tex.Apply();
        System.IO.File.WriteAllBytes("Assets/UI/White.png", tex.EncodeToPNG());
        AssetDatabase.ImportAsset("Assets/UI/White.png");
        var imp = (TextureImporter)AssetImporter.GetAtPath("Assets/UI/White.png");
        imp.textureType = TextureImporterType.Sprite; imp.SaveAndReimport();
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/White.png");
        var hud = GameObject.Find("HUD");
        foreach (var img in hud.GetComponentsInChildren<UnityEngine.UI.Image>(true)) img.sprite = sprite;
        var cap = hud.transform.Find("HealthBar/Caption").GetComponent<RectTransform>();
        cap.anchoredPosition = new Vector2(0, 8);
        EditorSceneManager.MarkSceneDirty(hud.scene); EditorSceneManager.SaveScene(hud.scene);
        return "ok";
    }
}
