using UnityEngine;

/// <summary>
/// Keeps every target in frame from a fixed, inclined top-down angle. It frames the targets'
/// centre and pulls back (within limits) as they spread apart. It only needs Transforms; it
/// knows nothing about the player, the enemy or health.
/// </summary>
[RequireComponent(typeof(Camera))]
public class TrackingCamera : MonoBehaviour
{
    [SerializeField] private Transform[] targets;

    [Header("Angle")]
    [Range(20f, 89f)] [SerializeField] private float pitch = 55f;
    [SerializeField] private float yaw = 0f;

    [Header("Framing")]
    [Tooltip("Height above each target's pivot that the camera aims at.")]
    [SerializeField] private float aimHeight = 1f;
    [Tooltip("Extra world units kept around the outermost targets.")]
    [SerializeField] private float padding = 5f;
    [SerializeField] private float minDistance = 12f;
    [SerializeField] private float maxDistance = 40f;

    [Header("Smoothing")]
    [SerializeField] private float smoothTime = 0.3f;

    private Camera cam;
    private Vector3 velocity;

    private void Awake() => cam = GetComponent<Camera>();

    private void Start()
    {
        // Start already framed instead of swooping in.
        if (TryGetDesiredPosition(out var pos)) transform.position = pos;
        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }

    private void LateUpdate()
    {
        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
        if (!TryGetDesiredPosition(out var desired)) return;
        transform.position = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);
    }

    private bool TryGetDesiredPosition(out Vector3 position)
    {
        position = default;
        bool any = false;
        Bounds bounds = default;

        foreach (var t in targets)
        {
            if (t == null) continue;
            Vector3 p = t.position + Vector3.up * aimHeight;
            if (!any) { bounds = new Bounds(p, Vector3.zero); any = true; }
            else bounds.Encapsulate(p);
        }
        if (!any) return false;

        // Distance at which the widest spread (plus padding) fits the narrower of the two view angles.
        float radius = new Vector2(bounds.extents.x, bounds.extents.z).magnitude + padding;
        float halfFov = Mathf.Deg2Rad * cam.fieldOfView * 0.5f;
        float halfNarrow = Mathf.Atan(Mathf.Tan(halfFov) * Mathf.Min(1f, cam.aspect));
        float distance = Mathf.Clamp(radius / Mathf.Sin(halfNarrow), minDistance, maxDistance);

        position = bounds.center - Quaternion.Euler(pitch, yaw, 0f) * Vector3.forward * distance;
        return true;
    }
}
