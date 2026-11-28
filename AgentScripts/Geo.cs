using UnityEngine; using Unity.AI.Navigation;
public static class Geo { public static string Run(){
 var sb=new System.Text.StringBuilder(); GameObject g=null; foreach(var o in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects()) if(o.name=="Geometry") g=o; sb.AppendLine("active:"+g.activeSelf);
 foreach(Transform t in g.transform){ var r=t.GetComponent<Renderer>(); var mf=t.GetComponent<MeshFilter>(); sb.AppendLine($"{t.name} pos:{t.position} scale:{t.lossyScale} mesh:{(mf?mf.sharedMesh.name:"-")} mat:{(r?r.sharedMaterial.name:"-")} bounds:{(r?r.bounds.size.ToString():"")}"); }
 foreach(var n in new[]{"RobotNavMesh","HumanNavMesh"}){ var s=GameObject.Find(n).GetComponent<NavMeshSurface>(); sb.AppendLine($"{n} collect:{s.collectObjects} agentType:{s.agentTypeID} useGeo:{s.useGeometry} layers:{s.layerMask.value} size:{s.size} center:{s.center}"); }
 return sb.ToString(); } }
