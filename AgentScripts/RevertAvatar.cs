using UnityEngine;
using UnityEditor;
public static class RevertAvatar
{
    public static string Go()
    {
        var imp = (ModelImporter)AssetImporter.GetAtPath("Assets/Mutant/Mutant.fbx");
        imp.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
        imp.sourceAvatar = null;
        imp.SaveAndReimport();
        var m = GameObject.Find("Mutant");
        var sb = new System.Text.StringBuilder();
        foreach (var c in m.GetComponents<Component>()) sb.AppendLine(c == null ? "MISSING" : c.GetType().Name);
        var av = AssetDatabase.LoadAssetAtPath<Avatar>("Assets/Mutant/Mutant.fbx");
        sb.AppendLine("avatar=" + (av ? av.name + " valid=" + av.isValid + " human=" + av.isHuman : "none"));
        sb.AppendLine("prefabStatus=" + PrefabUtility.GetPrefabInstanceStatus(m));
        return sb.ToString();
    }
}
