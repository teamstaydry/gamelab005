using System.Collections;
using UnityEngine;

/// <summary>
/// Shows a game over panel after the watched entity dies. It only listens to EntityDiedEvent;
/// it has no reference to the player's controls, animation or whoever killed them.
/// </summary>
public class GameOverUI : MonoBehaviour
{
    [SerializeField] private Health target;
    [Tooltip("Panel to show (message, background...). Hidden at start.")]
    [SerializeField] private GameObject panel;
    [Tooltip("Lets the death animation play before the message appears.")]
    [SerializeField] private float showDelay = 2f;

    private void OnEnable() => EventBus<EntityDiedEvent>.Subscribe(OnEntityDied);
    private void OnDisable() => EventBus<EntityDiedEvent>.Unsubscribe(OnEntityDied);

    private void Start()
    {
        if (panel != null) panel.SetActive(false);
    }

    private void OnEntityDied(EntityDiedEvent e)
    {
        if (target == null || e.EntityId != target.EntityId) return;
        StartCoroutine(ShowAfterDelay());
    }

    private IEnumerator ShowAfterDelay()
    {
        yield return new WaitForSeconds(showDelay);
        if (panel != null) panel.SetActive(true);
    }
}
