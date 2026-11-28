using System.Threading.Tasks; using UnityEngine; using UnityEngine.AI;
public static class CamTest { public static async Task<string> Run(){
  var cam=Camera.main; var e=GameObject.Find("Erika Archer"); var m=GameObject.Find("Mutant");
  string vis(){ bool Ok(Transform t){ var v=cam.WorldToViewportPoint(t.position+Vector3.up); return v.z>0&&v.x>0&&v.x<1&&v.y>0&&v.y<1;} return $"erika={Ok(e.transform)} mutant={Ok(m.transform)}"; }
  await Task.Delay(1500);
  string a=$"near: dist={Vector3.Distance(cam.transform.position,(e.transform.position+m.transform.position)/2):F1} pitch={cam.transform.eulerAngles.x:F0} {vis()}";
  var chase=m.GetComponent<ChaseAndAttack>(); chase.enabled=false; await Task.Delay(5000); var ag=m.GetComponent<NavMeshAgent>(); ag.enabled=true; bool w=ag.Warp(e.transform.position+new Vector3(18,0,16)); a+=" warp="+w;
  await Task.Delay(3000);
  a+=" mDist="+Vector3.Distance(e.transform.position,m.transform.position).ToString("F1");
  string b=$"far: dist={Vector3.Distance(cam.transform.position,(e.transform.position+m.transform.position)/2):F1} {vis()}";
  return a+"\n"+b; } }
