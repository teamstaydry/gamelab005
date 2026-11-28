using UnityEngine;

/// <summary>
/// Put on a GameObject with a trigger Collider. When ANY collider touches it, it publishes a
/// PowerUpCollectedEvent with the toucher's EntityId and removes itself. It knows nothing about players, NPCs or what the power-up does.
///
/// Who is allowed to collect is a physics-layer decision (Project Settings > Physics > Layer
/// Collision Matrix), not code.
/// </summary>
[RequireComponent(typeof(Collider))]
public class PowerUpPickup : MonoBehaviour
{
    [SerializeField] private PowerUpType type = PowerUpType.SpeedBoost;
    [SerializeField] private float spinSpeed = 90f;

    private bool collected;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void Update()
    {
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        // The entity is the collider's Rigidbody object if it has one, otherwise the collider's own object.
        var entity = other.attachedRigidbody != null ? other.attachedRigidbody.gameObject : other.gameObject;

        collected = true;
        EventBus<PowerUpCollectedEvent>.Publish(
            new PowerUpCollectedEvent(entity.GetEntityId(), type, transform.position));
        Destroy(gameObject);
    }
}
