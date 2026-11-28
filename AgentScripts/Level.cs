using UnityEngine; using UnityEngine.SceneManagement; using Unity.AI.Navigation;
public static class Level { public static string Run(){
 var sb=new System.Text.StringBuilder(); var sc=SceneManager.GetActiveScene(); sb.AppendLine(sc.path+" dirty:"+sc.isDirty);
 foreach(var g in sc.GetRootGameObjects()){ var rs=g.GetComponentsInChildren<Renderer>(); Bounds b=default; bool f=false; foreach(var r in rs){ if(!f){b=r.bounds;f=true;} else b.Encapsulate(r.bounds);} 
  sb.AppendLine($"{g.name} kids:{g.transform.childCount} pos:{g.transform.position} "+(f?$"center:{b.center} size:{b.size}":"")+" surf:"+(g.GetComponent<NavMeshSurface>()!=null)); }
 var pl=GameObject.Find("Erika Archer"); var mu=GameObject.Find("Mutant");
 sb.AppendLine("Erika "+pl.transform.position+" Mutant "+mu.transform.position);
 sb.AppendLine("pipeline:"+(UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline!=null?UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline.name:"builtin"));
 return sb.ToString(); } }
