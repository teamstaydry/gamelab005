using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using System.Threading.Tasks;
public static class Diag
{
    public static string Static()
    {
        var sb = new System.Text.StringBuilder();
        foreach (var f in new[]{"Mutant","Mutant Walking","Mutant Jump Attack","Mutant Dying","Mutant Breathing Idle"})
        {
            var imp = AssetImporter.GetAtPath($"Assets/Mutant/{f}.fbx") as ModelImporter;
            if (imp == null) { sb.AppendLine(f + ": missing"); continue; }
            var av = AssetDatabase.LoadAssetAtPath<Avatar>($"Assets/Mutant/{f}.fbx");
            sb.AppendLine($"{f}: rig={imp.animationType} avatarSetup={imp.avatarSetup} avatar={(av? av.name+" valid="+av.isValid+" human="+av.isHuman : "none")} src={(imp.sourceAvatar? imp.sourceAvatar.name:"-")}");
        }
        var m = GameObject.Find("Mutant");
        var a = m.GetComponent<Animator>();
        sb.AppendLine($"scene animator: avatar={(a.avatar ? a.avatar.name+" valid="+a.avatar.isValid+" human="+a.avatar.isHuman : "NONE")} enabled={a.enabled} ctrl={(a.runtimeAnimatorController?a.runtimeAnimatorController.name:"NONE")} hasBound={a.hasBoundPlayables} cull={a.cullingMode}");
        var ctrl = AssetDatabase.LoadAssetAtPath<AnimatorController>("Assets/Mutant/MutantAnimator.controller");
        foreach (var s in ctrl.layers[0].stateMachine.states)
        {
            var clip = s.state.motion as AnimationClip;
            sb.AppendLine($"state {s.state.name}: clip={(clip?clip.name+" len="+clip.length+" loop="+clip.isLooping+" human="+clip.isHumanMotion:"NONE")}");
        }
        return sb.ToString();
    }
    public static async Task<string> Live()
    {
        var m = GameObject.Find("Mutant");
        var a = m.GetComponent<Animator>();
        var bone = m.GetComponentInChildren<SkinnedMeshRenderer>().rootBone;
        var sb = new System.Text.StringBuilder();
        for (int i = 0; i < 6; i++)
        {
            var info = a.GetCurrentAnimatorClipInfo(0);
            sb.AppendLine($"t={i*0.5:F1} clip={(info.Length>0?info[0].clip.name:"none")} nt={a.GetCurrentAnimatorStateInfo(0).normalizedTime:F2} speed={a.GetFloat("speed"):F2} boneLocalRot={(bone?bone.localEulerAngles.ToString():"nobone")} animSpeed={a.speed}");
            await Task.Delay(500);
        }
        return sb.ToString();
    }
}
