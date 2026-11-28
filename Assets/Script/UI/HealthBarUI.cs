using TMPro;
using UnityEngine;

/// <summary>
/// HUD health bar. It has no reference to whoever deals damage or heals; it only listens to
/// HealthGainedEvent / HealthLostEvent for the target it was given.
/// </summary>
public class HealthBarUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Health target;
    [SerializeField] private UnityEngine.UI.Image fill;
    [SerializeField] private UnityEngine.UI.Image flash;   // brief overlay on damage / heal
    [SerializeField] private TextMeshProUGUI label;

    [Header("Colors")]
    [SerializeField] private Color healthyColor = new Color(0.30f, 0.80f, 0.35f);
    [SerializeField] private Color lowColor = new Color(0.85f, 0.20f, 0.20f);
    [SerializeField] private Color damageFlash = new Color(1f, 0.15f, 0.15f, 0.6f);
    [SerializeField] private Color healFlash = new Color(0.4f, 1f, 0.5f, 0.6f);
    [SerializeField] private float flashFadeSpeed = 3f;

    private void OnEnable()
    {
        EventBus<HealthLostEvent>.Subscribe(OnHealthLost);
        EventBus<HealthGainedEvent>.Subscribe(OnHealthGained);
    }

    private void OnDisable()
    {
        EventBus<HealthLostEvent>.Unsubscribe(OnHealthLost);
        EventBus<HealthGainedEvent>.Unsubscribe(OnHealthGained);
    }

    private void Start()
    {
        // Events only fire on change, so read the starting value once.
        if (target != null) Refresh(target.CurrentHealth, target.MaxHealth);
        if (flash != null) flash.color = Color.clear;
    }

    private void Update()
    {
        if (flash == null || flash.color.a <= 0f) return;

        var c = flash.color;
        c.a = Mathf.MoveTowards(c.a, 0f, flashFadeSpeed * Time.deltaTime);
        flash.color = c;
    }

    private void OnHealthLost(HealthLostEvent e) =>
        OnHealthChanged(e.TargetId, e.CurrentHealth, e.MaxHealth, damageFlash);

    private void OnHealthGained(HealthGainedEvent e) =>
        OnHealthChanged(e.TargetId, e.CurrentHealth, e.MaxHealth, healFlash);

    private void OnHealthChanged(EntityId targetId, float current, float max, Color flashColor)
    {
        if (target == null || targetId != target.EntityId) return;

        Refresh(current, max);
        if (flash != null) flash.color = flashColor;
    }

    private void Refresh(float current, float max)
    {
        float t = max > 0f ? current / max : 0f;
        if (fill != null)
        {
            fill.fillAmount = t;
            fill.color = Color.Lerp(lowColor, healthyColor, t);
        }
        if (label != null) label.text = $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";
    }
}
