using UnityEngine; using UnityEditor; using UnityEditor.SceneManagement;
public static class WireCam { public static string Run(){
  var cam=Camera.main.gameObject; var sb=new System.Text.StringBuilder();
  foreach(var c in cam.GetComponents<Component>()) sb.Append(c.GetType().Name+",");
  var tc=cam.GetComponent<TrackingCamera>(); if(tc==null) tc=Undo.AddComponent<TrackingCamera>(cam);
  var so=new SerializedObject(tc); var arr=so.FindProperty("targets"); arr.arraySize=2;
  arr.GetArrayElementAtIndex(0).objectReferenceValue=GameObject.Find("Erika Archer").transform;
  arr.GetArrayElementAtIndex(1).objectReferenceValue=GameObject.Find("Mutant").transform;
  so.ApplyModifiedProperties();
  EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene()); EditorSceneManager.SaveOpenScenes();
  return sb.ToString(); } }
