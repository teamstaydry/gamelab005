using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
public static class FixAvatar
{
    public static string Go()
    {
        var src = AssetDatabase.LoadAssetAtPath<Avatar>("Assets/Mutant/Mutant Walking.fbx");
        var imp = (ModelImporter)AssetImporter.GetAtPath("Assets/Mutant/Mutant.fbx");
        imp.avatarSetup = ModelImporterAvatarSetup.CopyFromOther;
        imp.sourceAvatar = src;
        imp.SaveAndReimport();
        var av = AssetDatabase.LoadAssetAtPath<Avatar>("Assets/Mutant/Mutant.fbx");
        return $"Mutant.fbx avatar={(av ? av.name + " valid=" + av.isValid + " human=" + av.isHuman : "none")} setup={imp.avatarSetup}";
    }
}
