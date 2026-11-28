using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class Wire {
  public static string Run(){
    var erika = GameObject.Find("Erika Archer");
    var hud = GameObject.Find("HUD");
    if (erika.GetComponent<DeathHandler>()==null) {
      var dh = Undo.AddComponent<DeathHandler>(erika);
      var so = new SerializedObject(dh);
      var arr = so.FindProperty("disableOnDeath");
      arr.arraySize = 2;
      arr.GetArrayElementAtIndex(0).objectReferenceValue = erika.GetComponent<ClickToMoveAnimated>();
      arr.GetArrayElementAtIndex(1).objectReferenceValue = erika.GetComponent<DodgeDive>();
      so.ApplyModifiedProperties();
    }
    var existing = hud.transform.Find("GameOverPanel");
    if (existing==null) {
      var panel = new GameObject("GameOverPanel", typeof(RectTransform), typeof(Image));
      Undo.RegisterCreatedObjectUndo(panel,"GameOver");
      panel.transform.SetParent(hud.transform,false);
      var rt=(RectTransform)panel.transform; rt.anchorMin=Vector2.zero; rt.anchorMax=Vector2.one; rt.offsetMin=rt.offsetMax=Vector2.zero;
      panel.GetComponent<Image>().color=new Color(0,0,0,0.6f);
      var txt = new GameObject("Message", typeof(RectTransform), typeof(TMPro.TextMeshProUGUI));
      txt.transform.SetParent(panel.transform,false);
      var trt=(RectTransform)txt.transform; trt.anchorMin=Vector2.zero; trt.anchorMax=Vector2.one; trt.offsetMin=trt.offsetMax=Vector2.zero;
      var t=txt.GetComponent<TMPro.TextMeshProUGUI>(); t.text="GAME OVER"; t.fontSize=96; t.alignment=TMPro.TextAlignmentOptions.Center; t.color=new Color(0.9f,0.15f,0.15f);
      var ui = Undo.AddComponent<GameOverUI>(hud);
      var so = new SerializedObject(ui);
      so.FindProperty("target").objectReferenceValue = erika.GetComponent<Health>();
      so.FindProperty("panel").objectReferenceValue = panel;
      so.ApplyModifiedProperties();
      panel.SetActive(false);
    }
    EditorSceneManager.SaveOpenScenes();
    var ctrl = erika.GetComponentInChildren<Animator>().runtimeAnimatorController;
    return "ok; controller="+ctrl.name;
  }
}
