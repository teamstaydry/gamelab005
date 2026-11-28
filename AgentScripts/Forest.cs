using System.Collections.Generic;
using UnityEngine; using UnityEditor; using UnityEditor.SceneManagement; using Unity.AI.Navigation;
public static class Forest {
  static Material Mat(string name, Color c){
    string path="Assets/Materials/"+name+".mat";
    var m=AssetDatabase.LoadAssetAtPath<Material>(path);
    if(m==null){ m=new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m,path); }
    m.SetColor("_BaseColor",c); m.SetFloat("_Smoothness",0.05f); EditorUtility.SetDirty(m); return m;
  }
  static void Strip(GameObject g){ var c=g.GetComponent<Collider>(); if(c) Object.DestroyImmediate(c); }
  public static string Run(){
    var ground=Mat("Forest_Ground",new Color(0.23f,0.40f,0.16f));
    var bark=Mat("Forest_Bark",new Color(0.30f,0.20f,0.12f));
    var leaf=Mat("Forest_Leaves",new Color(0.12f,0.33f,0.14f));
    var leaf2=Mat("Forest_LeavesLight",new Color(0.20f,0.42f,0.16f));

    // Tree prefab: trunk + 3 stacked foliage blobs
    System.IO.Directory.CreateDirectory("Assets/Prefabs");
    string pp="Assets/Prefabs/ForestTree.prefab";
    var tree=new GameObject("ForestTree");
    var trunk=GameObject.CreatePrimitive(PrimitiveType.Cylinder); trunk.name="Trunk"; trunk.transform.SetParent(tree.transform,false);
    trunk.transform.localScale=new Vector3(0.5f,1.75f,0.5f); trunk.transform.localPosition=new Vector3(0,1.75f,0);
    trunk.GetComponent<Renderer>().sharedMaterial=bark; Strip(trunk);
    var col=tree.AddComponent<CapsuleCollider>(); col.radius=0.3f; col.height=3.5f; col.center=new Vector3(0,1.75f,0);
    float[] ys={3.4f,4.5f,5.5f}; float[] ss={3.4f,2.6f,1.7f};
    for(int i=0;i<3;i++){ var b=GameObject.CreatePrimitive(PrimitiveType.Sphere); b.name="Foliage"+i; b.transform.SetParent(tree.transform,false);
      b.transform.localPosition=new Vector3(0,ys[i],0); b.transform.localScale=new Vector3(ss[i],ss[i]*0.85f,ss[i]);
      b.GetComponent<Renderer>().sharedMaterial=i==1?leaf2:leaf; Strip(b); }
    var prefab=PrefabUtility.SaveAsPrefabAsset(tree,pp); Object.DestroyImmediate(tree);

    // Clean any previous forest, then build
    var old=GameObject.Find("Forest"); if(old) Object.DestroyImmediate(old);
    var root=new GameObject("Forest");
    var plane=GameObject.CreatePrimitive(PrimitiveType.Plane); plane.name="Ground"; plane.transform.SetParent(root.transform,false);
    plane.transform.localScale=new Vector3(5,1,5); plane.GetComponent<Renderer>().sharedMaterial=ground;
    var trees=new GameObject("Trees"); trees.transform.SetParent(root.transform,false);

    // Sparse scatter: min spacing 6, keep spawn area (Erika / Mutant / pickup near (0,3)) clear, 3u edge margin
    var rng=new System.Random(7); var pts=new List<Vector2>(); int tries=0;
    while(pts.Count<32 && tries++<5000){
      var p=new Vector2((float)(rng.NextDouble()*44-22),(float)(rng.NextDouble()*44-22));
      if((p-new Vector2(0,3)).magnitude<9f) continue;
      // keep the camera's line of sight to the spawn area clear (camera at ~(4.35,-16.9))
      { var a=new Vector2(4.35f,-16.9f); var b2=new Vector2(0,3); var ab=b2-a; float tt=Mathf.Clamp01(Vector2.Dot(p-a,ab)/ab.sqrMagnitude); if((p-(a+ab*tt)).magnitude<7f) continue; }
      bool ok=true; foreach(var q in pts) if((p-q).magnitude<6f){ok=false;break;} if(!ok) continue;
      pts.Add(p);
      var t=(GameObject)PrefabUtility.InstantiatePrefab(prefab,trees.transform);
      float s=0.8f+(float)rng.NextDouble()*0.6f;
      t.transform.position=new Vector3(p.x,0,p.y); t.transform.rotation=Quaternion.Euler(0,(float)rng.NextDouble()*360,0); t.transform.localScale=Vector3.one*s;
      t.name="Tree_"+pts.Count;
    }

    // House remnants sit inside the forest area: disable (not delete)
    foreach(var n in new[]{"wall1","wall2","wall3","wall4","roof"}){ var o=GameObject.Find(n); if(o) o.SetActive(false); }

    foreach(var n in new[]{"RobotNavMesh","HumanNavMesh"}) GameObject.Find(n).GetComponent<NavMeshSurface>().BuildNavMesh();
    EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene()); EditorSceneManager.SaveOpenScenes(); AssetDatabase.SaveAssets();
    return "trees:"+pts.Count+" tries:"+tries;
  }
}
