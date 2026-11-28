using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;
using UI = UnityEngine.UI;

public static class BuildHud
{
    static Sprite box => AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd");

    static RectTransform Rt(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }
    static void Anchor(RectTransform r, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        r.anchorMin = r.anchorMax = anchor; r.pivot = anchor;
        r.anchoredPosition = pos; r.sizeDelta = size;
    }
    static void Stretch(RectTransform r, float inset)
    {
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one;
        r.offsetMin = new Vector2(inset, inset); r.offsetMax = new Vector2(-inset, -inset);
    }
    static UI.Image Img(RectTransform r, Color c)
    {
        var i = r.gameObject.AddComponent<UI.Image>();
        i.sprite = box; i.color = c; i.raycastTarget = false; return i;
    }
    static TextMeshProUGUI Txt(RectTransform r, string text, float size, TextAlignmentOptions a)
    {
        var t = r.gameObject.AddComponent<TextMeshProUGUI>();
        t.text = text; t.fontSize = size; t.alignment = a; t.color = Color.white; t.raycastTarget = false; return t;
    }

    public static string All()
    {
        if (GameObject.Find("HUD") != null) return "HUD already exists";
        var player = Object.FindAnyObjectByType<PlayerController>();
        var health = player.GetComponent<Health>();

        var canvasGo = new GameObject("HUD", typeof(Canvas), typeof(UI.CanvasScaler), typeof(UI.GraphicRaycaster));
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.GetComponent<UI.CanvasScaler>();
        scaler.uiScaleMode = UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        if (Object.FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
            new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem),
                typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule));

        // Health bar (bottom-left)
        var panel = Rt("HealthBar", canvasGo.transform);
        Anchor(panel, new Vector2(0, 0), new Vector2(40, 40), new Vector2(420, 56));
        Img(panel, new Color(0.08f, 0.08f, 0.1f, 0.85f));
        var fillRt = Rt("Fill", panel); Stretch(fillRt, 6);
        var fill = Img(fillRt, new Color(0.3f, 0.8f, 0.35f));
        fill.type = UI.Image.Type.Filled; fill.fillMethod = UI.Image.FillMethod.Horizontal; fill.fillOrigin = 0; fill.fillAmount = 1f;
        var flashRt = Rt("Flash", panel); Stretch(flashRt, 0);
        var flash = Img(flashRt, Color.clear);
        var labelRt = Rt("Label", panel); Stretch(labelRt, 0);
        var label = Txt(labelRt, "100 / 100", 28, TextAlignmentOptions.Center);
        label.fontStyle = FontStyles.Bold;
        var hpRt = Rt("Caption", panel);
        Anchor(hpRt, new Vector2(0, 1), new Vector2(0, 4), new Vector2(200, 30));
        Txt(hpRt, "HEALTH", 20, TextAlignmentOptions.BottomLeft);

        var bar = panel.gameObject.AddComponent<HealthBarUI>();
        var so = new SerializedObject(bar);
        so.FindProperty("target").objectReferenceValue = health;
        so.FindProperty("fill").objectReferenceValue = fill;
        so.FindProperty("flash").objectReferenceValue = flash;
        so.FindProperty("label").objectReferenceValue = label;
        so.ApplyModifiedPropertiesWithoutUndo();

        // Power-up toast (top-center) + counter (top-right)
        var toastRt = Rt("PowerUpToast", canvasGo.transform);
        Anchor(toastRt, new Vector2(0.5f, 1), new Vector2(0, -60), new Vector2(700, 70));
        var toast = Txt(toastRt, "", 44, TextAlignmentOptions.Center);
        toast.color = new Color(1f, 0.85f, 0.2f); toast.fontStyle = FontStyles.Bold;

        var counterRt = Rt("PowerUpCounter", canvasGo.transform);
        Anchor(counterRt, new Vector2(1, 1), new Vector2(-40, -40), new Vector2(320, 40));
        var counter = Txt(counterRt, "Power-ups: 0", 28, TextAlignmentOptions.TopRight);

        var ui = canvasGo.AddComponent<PowerUpToastUI>();
        var so2 = new SerializedObject(ui);
        so2.FindProperty("player").objectReferenceValue = player.gameObject;
        so2.FindProperty("toastLabel").objectReferenceValue = toast;
        so2.FindProperty("counterLabel").objectReferenceValue = counter;
        so2.ApplyModifiedPropertiesWithoutUndo();

        // Controls hint (bottom-right)
        var hintRt = Rt("ControlsHint", canvasGo.transform);
        Anchor(hintRt, new Vector2(1, 0), new Vector2(-40, 40), new Vector2(520, 40));
        var hint = Txt(hintRt, "WASD move   J damage   K heal", 24, TextAlignmentOptions.BottomRight);
        hint.color = new Color(1, 1, 1, 0.7f);

        EditorSceneManager.MarkSceneDirty(canvasGo.scene);
        EditorSceneManager.SaveScene(canvasGo.scene);
        return "built";
    }
}
