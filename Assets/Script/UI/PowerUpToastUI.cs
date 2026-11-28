using System.Collections;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;

/// <summary>
/// Shows a short "Collected: Speed Boost" message when the player picks up a power-up,
/// and keeps a running count of pickups. Listens to PowerUpCollectedEvent only.
/// </summary>
public class PowerUpToastUI : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Only pickups collected by this object are shown. Leave empty to show every pickup.")]
    [SerializeField] private GameObject player;
    [SerializeField] private TextMeshProUGUI toastLabel;
    [SerializeField] private TextMeshProUGUI counterLabel;

    [Header("Toast")]
    [SerializeField] private float showSeconds = 2f;

    private int collectedCount;
    private Coroutine hideRoutine;

    private void OnEnable() => EventBus<PowerUpCollectedEvent>.Subscribe(OnCollected);
    private void OnDisable() => EventBus<PowerUpCollectedEvent>.Unsubscribe(OnCollected);

    private void Start()
    {
        if (toastLabel != null) toastLabel.gameObject.SetActive(false);
        UpdateCounter();
    }

    private void OnCollected(PowerUpCollectedEvent e)
    {
        if (player != null && e.CollectorId != player.GetEntityId()) return;

        collectedCount++;
        UpdateCounter();
        ShowToast($"Collected: {Prettify(e.Type)}");
    }

    private void ShowToast(string message)
    {
        if (toastLabel == null) return;

        toastLabel.text = message;
        toastLabel.gameObject.SetActive(true);
        if (hideRoutine != null) StopCoroutine(hideRoutine);
        hideRoutine = StartCoroutine(HideAfterDelay());
    }

    private IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(showSeconds);
        toastLabel.gameObject.SetActive(false);
        hideRoutine = null;
    }

    private void UpdateCounter()
    {
        if (counterLabel != null) counterLabel.text = $"Power-ups: {collectedCount}";
    }

    // "SpeedBoost" -> "Speed Boost"
    private static string Prettify(PowerUpType type) =>
        Regex.Replace(type.ToString(), "(?<!^)([A-Z])", " $1");
}
