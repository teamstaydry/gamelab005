using UnityEngine;
using UnityEngine.SceneManagement;
public static class Inspect {
  static string P(Transform t){ return t.parent==null? t.name : P(t.parent)+"/"+t.name; }
  public static string Run(){
    var sb=new System.Text.StringBuilder();
    sb.AppendLine("scene:"+SceneManager.GetActiveScene().path+" dirty:"+SceneManager.GetActiveScene().isDirty);
    foreach(var h in Object.FindObjectsByType<Health>(FindObjectsInactive.Include)){
      sb.AppendLine("Health: "+P(h.transform)+" comps:"+string.Join(",",System.Array.ConvertAll(h.GetComponents<Component>(),c=>c.GetType().Name)));
    }
    foreach(var c in Object.FindObjectsByType<ChaseAndAttack>(FindObjectsInactive.Include)) sb.AppendLine("Chase: "+P(c.transform));
    foreach(var c in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include)) sb.AppendLine("Canvas: "+P(c.transform)+" mode:"+c.renderMode);
    foreach(var c in Object.FindObjectsByType<TMPro.TextMeshProUGUI>(FindObjectsInactive.Include)) sb.AppendLine("TMP: "+P(c.transform)+" size:"+c.fontSize+" font:"+c.font.name);
    return sb.ToString();
  }
}
