using UnityEngine;

/// <summary>
/// Put this on the Main Camera. Drag your Character into "Target".
/// The camera smoothly follows the player, and can optionally stay inside level bounds.
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    [Tooltip("The object to follow (your Character).")]
    [SerializeField] private Transform target;

    [Header("Follow Settings")]
    [Tooltip("Offset from the player. Z must stay -10 so the camera can see the scene.")]
    [SerializeField] private Vector3 offset = new Vector3(0f, 1f, -10f);
    [Tooltip("How long the camera takes to catch up. 0 = instant, higher = smoother/slower.")]
    [SerializeField] private float smoothTime = 0.15f;
    [Tooltip("Turn off if you only want the camera to move left/right.")]
    [SerializeField] private bool followVertical = true;

    [Header("Level Bounds (optional)")]
    [Tooltip("Stops the camera from showing empty space past the edges of your level.")]
    [SerializeField] private bool useBounds = false;
    [SerializeField] private Vector2 minPosition = new Vector2(-10f, -5f);
    [SerializeField] private Vector2 maxPosition = new Vector2(10f, 5f);

    private Vector3 velocity;

    private void Start()
    {
        // Start already on the player instead of sliding in from elsewhere
        if (target != null)
            transform.position = GetTargetPosition();
    }

    private void LateUpdate()
    {
        if (target == null) return;

        transform.position = Vector3.SmoothDamp(transform.position, GetTargetPosition(), ref velocity, smoothTime);
    }

    private Vector3 GetTargetPosition()
    {
        Vector3 desired = target.position + offset;

        if (!followVertical)
            desired.y = transform.position.y;

        if (useBounds)
        {
            desired.x = Mathf.Clamp(desired.x, minPosition.x, maxPosition.x);
            desired.y = Mathf.Clamp(desired.y, minPosition.y, maxPosition.y);
        }

        desired.z = offset.z;
        return desired;
    }

    // Draws the bounds box in the Scene view so you can line it up with your level
    private void OnDrawGizmosSelected()
    {
        if (!useBounds) return;
        Gizmos.color = Color.yellow;
        Vector3 center = new Vector3((minPosition.x + maxPosition.x) / 2f, (minPosition.y + maxPosition.y) / 2f, 0f);
        Vector3 size = new Vector3(maxPosition.x - minPosition.x, maxPosition.y - minPosition.y, 0f);
        Gizmos.DrawWireCube(center, size);
    }
}