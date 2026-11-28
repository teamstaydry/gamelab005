using System.Threading.Tasks;
using UnityEngine;
public static class Kill {
  public static async Task<string> Run(){
    var erika = GameObject.Find("Erika Archer");
    var mutant = GameObject.Find("Mutant");
    erika.GetComponent<Health>().TakeDamage(1000f, mutant.GetEntityId());
    await Task.Delay(3000);
    var panel = GameObject.Find("HUD").transform.Find("GameOverPanel").gameObject;
    var st = erika.GetComponentInChildren<Animator>().GetCurrentAnimatorStateInfo(0);
    return $"panelActive={panel.activeSelf} dieState={st.IsName("die")} clickEnabled={erika.GetComponent<ClickToMoveAnimated>().enabled} chaseEnabled={mutant.GetComponent<ChaseAndAttack>().enabled}";
  }
}
