using UnityEngine;

// Skill 26: Enemy detection
// The drone sees the player if: close enough + inside the view angle + nothing in between.
// In a dark zone the drone has to be much closer.
// The flashlight uses the same angle and range, so what you see is what the drone sees.
public class DroneSensor : MonoBehaviour
{
    public Transform player;
    public float viewDistance = 10f;
    [Range(10f, 120f)] public float viewAngle = 60f;      // full cone angle
    [Range(0f, 1f)] public float darkMultiplier = 0.35f;  // in the dark, see only 35% as far
    public float eyeHeight = 0f;                          // offset from the drone's pivot
    public float playerAimHeight = 1f;                    // look at the player's chest
    public Light flashlight;                              // spot light on the drone

    void Update()
    {
        // Keep the flashlight matched to the real detection cone
        if (flashlight != null)
        {
            flashlight.spotAngle = viewAngle;
            flashlight.range = viewDistance;
        }
    }

    public bool CanSeePlayer()
    {
        if (player == null) return false;

        Vector3 eye = transform.position + Vector3.up * eyeHeight;
        Vector3 target = player.position + Vector3.up * playerAimHeight;
        Vector3 toPlayer = target - eye;

        // 1. Distance (shorter in the dark)
        float range = DarkZone.PlayerInDark ? viewDistance * darkMultiplier : viewDistance;
        if (toPlayer.magnitude > range) return false;

        // 2. Angle: is the player inside the cone?
        if (Vector3.Angle(transform.forward, toPlayer) > viewAngle * 0.5f) return false;

        // 3. Line of sight: is a wall in the way?
        RaycastHit hit;
        if (Physics.Raycast(eye, toPlayer.normalized, out hit, range, ~0, QueryTriggerInteraction.Ignore))
        {
            return hit.transform == player || hit.transform.IsChildOf(player);
        }
        return false;
    }

    // Draw the cone in the Scene view
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 left = Quaternion.Euler(0f, -viewAngle * 0.5f, 0f) * transform.forward;
        Vector3 right = Quaternion.Euler(0f, viewAngle * 0.5f, 0f) * transform.forward;
        Gizmos.DrawRay(transform.position, left * viewDistance);
        Gizmos.DrawRay(transform.position, right * viewDistance);
        Gizmos.DrawRay(transform.position, transform.forward * viewDistance);
    }
}
