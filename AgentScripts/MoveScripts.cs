using UnityEngine;
using UnityEditor;
public static class MoveScripts
{
    public static string Go()
    {
        // MoveAsset keeps the GUID, so the scene reference to PowerUpPickup stays intact.
        var err = AssetDatabase.MoveAsset("Assets/Script/UI/PowerUpPickup.cs", "Assets/Script/PowerUpPickup.cs");
        AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
        return string.IsNullOrEmpty(err) ? "moved" : "error: " + err;
    }
}
