using System.Threading.Tasks;
using UnityEngine;
public static class Kill2 {
  public static async Task<string> Run(){
    var erika = GameObject.Find("Erika Archer"); var mutant = GameObject.Find("Mutant");
    // let the real attack land and kill her
    erika.GetComponent<Health>().TakeDamage(99f);
    var start = erika.transform.position; var m0 = mutant.transform.position;
    mutant.transform.position = erika.transform.position + Vector3.forward*1f;
    float t=0; while(erika.GetComponent<Health>().CurrentHealth>0 && t<15){ await Task.Delay(100); t+=0.1f; }
    var atDeath = mutant.transform.position;
    await Task.Delay(9000);
    var c = mutant.GetComponent<ChaseAndAttack>();
    return $"diedAfter={t:F1}s dist@death={Vector3.Distance(atDeath,erika.transform.position):F1} distNow={Vector3.Distance(mutant.transform.position,erika.transform.position):F1} chaseEnabled={c.enabled}";
  }
}
