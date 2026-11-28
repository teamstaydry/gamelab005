using UnityEngine;
using UnityEditor;

public static class BuildVfx
{
    static Texture2D MakeTex(string path, int size, System.Func<float, float> alphaByRadius)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f) / size * 2f - 1f, dy = (y + 0.5f) / size * 2f - 1f;
                float r = Mathf.Sqrt(dx * dx + dy * dy);
                tex.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(alphaByRadius(r))));
            }
        tex.Apply();
        System.IO.File.WriteAllBytes(path, tex.EncodeToPNG());
        AssetDatabase.ImportAsset(path);
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        imp.alphaIsTransparency = true; imp.mipmapEnabled = false; imp.wrapMode = TextureWrapMode.Clamp;
        imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    static Material MakeMat(string path, Texture2D tex, bool additive)
    {
        var mat = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
        mat.SetFloat("_Surface", 1f);
        mat.SetFloat("_Blend", additive ? 2f : 0f);
        mat.SetFloat("_SrcBlend", 5f);
        mat.SetFloat("_DstBlend", additive ? 1f : 10f);
        mat.SetFloat("_ZWrite", 0f);
        mat.SetOverrideTag("RenderType", "Transparent");
        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        if (additive) mat.EnableKeyword("_ALPHAPREMULTIPLY_ON");
        mat.renderQueue = 3000;
        mat.SetTexture("_BaseMap", tex);
        mat.SetColor("_BaseColor", Color.white);
        AssetDatabase.CreateAsset(mat, path);
        return mat;
    }

    static ParticleSystem MakePS(string name, Transform parent, Material mat, float life, float size, Color color, int burst)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = ps.main;
        main.duration = 1f; main.loop = false; main.playOnAwake = true;
        main.startLifetime = life; main.startSize = size; main.startColor = color;
        main.startSpeed = 0f; main.simulationSpace = ParticleSystemSimulationSpace.World;
        var em = ps.emission; em.rateOverTime = 0f;
        em.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)burst) });
        var shape = ps.shape; shape.enabled = false;
        var r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = mat;
        return ps;
    }

    static Gradient FadeOut(Color c, float startAlpha)
    {
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(c, 0f), new GradientColorKey(c, 1f) },
                  new[] { new GradientAlphaKey(startAlpha, 0f), new GradientAlphaKey(startAlpha * 0.6f, 0.4f), new GradientAlphaKey(0f, 1f) });
        return g;
    }

    public static string Go()
    {
        System.IO.Directory.CreateDirectory("Assets/VFX");
        var soft = MakeTex("Assets/VFX/SoftCircle.png", 64, r => 1f - Mathf.SmoothStep(0f, 1f, r));
        var ring = MakeTex("Assets/VFX/Ring.png", 128, r => r > 1f ? 0f : Mathf.SmoothStep(0f, 1f, 1f - Mathf.Abs(r - 0.82f) / 0.16f));
        var matAdd = MakeMat("Assets/VFX/ImpactAdditive.mat", soft, true);
        var matRing = MakeMat("Assets/VFX/ImpactRing.mat", ring, true);
        var matDust = MakeMat("Assets/VFX/ImpactDust.mat", soft, false);

        var root = new GameObject("ImpactVFX");

        // Flash
        var flash = MakePS("Flash", root.transform, matAdd, 0.18f, 3.2f, new Color(1f, 0.85f, 0.55f), 1);
        var fcol = flash.colorOverLifetime; fcol.enabled = true; fcol.color = FadeOut(Color.white, 1f);
        flash.transform.localPosition = new Vector3(0, 0.3f, 0);

        // Shockwave ring (flat on the ground)
        var ringPs = MakePS("Shockwave", root.transform, matRing, 0.55f, 6.5f, new Color(1f, 0.7f, 0.35f), 1);
        ringPs.GetComponent<ParticleSystemRenderer>().renderMode = ParticleSystemRenderMode.HorizontalBillboard;
        ringPs.transform.localPosition = new Vector3(0, 0.05f, 0);
        var rsz = ringPs.sizeOverLifetime; rsz.enabled = true;
        rsz.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0, 0.08f, 0, 3f), new Keyframe(1, 1f, 0.3f, 0)));
        var rcol = ringPs.colorOverLifetime; rcol.enabled = true; rcol.color = FadeOut(Color.white, 1f);

        // Dust cloud
        var dust = MakePS("Dust", root.transform, matDust, 0.9f, 1.2f, new Color(0.62f, 0.55f, 0.47f), 16);
        var dm = dust.main; dm.startLifetime = new ParticleSystem.MinMaxCurve(0.6f, 1.1f);
        dm.startSize = new ParticleSystem.MinMaxCurve(0.7f, 1.6f); dm.startSpeed = new ParticleSystem.MinMaxCurve(2.5f, 5f);
        dm.startRotation = new ParticleSystem.MinMaxCurve(0f, 6.28f); dm.gravityModifier = -0.05f;
        var ds = dust.shape; ds.enabled = true; ds.shapeType = ParticleSystemShapeType.Hemisphere; ds.radius = 0.4f;
        dust.transform.localRotation = Quaternion.Euler(-90, 0, 0);
        dust.transform.localPosition = new Vector3(0, 0.1f, 0);
        var dd = dust.limitVelocityOverLifetime; dd.enabled = true; dd.dampen = 0.15f; dd.limit = 1.5f;
        var dsz = dust.sizeOverLifetime; dsz.enabled = true;
        dsz.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0, 0.5f), new Keyframe(1, 1.4f)));
        var dcol = dust.colorOverLifetime; dcol.enabled = true; dcol.color = FadeOut(Color.white, 0.8f);

        // Sparks / debris
        var sparks = MakePS("Sparks", root.transform, matAdd, 0.6f, 0.12f, new Color(1f, 0.75f, 0.3f), 24);
        var sm = sparks.main; sm.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.75f);
        sm.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.18f); sm.startSpeed = new ParticleSystem.MinMaxCurve(5f, 10f); sm.gravityModifier = 1.6f;
        var ss = sparks.shape; ss.enabled = true; ss.shapeType = ParticleSystemShapeType.Cone; ss.angle = 50f; ss.radius = 0.2f;
        sparks.transform.localRotation = Quaternion.Euler(-90, 0, 0);
        sparks.transform.localPosition = new Vector3(0, 0.1f, 0);
        var sr = sparks.GetComponent<ParticleSystemRenderer>(); sr.renderMode = ParticleSystemRenderMode.Stretch; sr.velocityScale = 0.08f; sr.lengthScale = 2.5f;
        var scol = sparks.colorOverLifetime; scol.enabled = true; scol.color = FadeOut(Color.white, 1f);

        PrefabUtility.SaveAsPrefabAsset(root, "Assets/VFX/ImpactVFX.prefab");
        Object.DestroyImmediate(root);
        AssetDatabase.SaveAssets();
        return "built Assets/VFX/ImpactVFX.prefab";
    }
}
