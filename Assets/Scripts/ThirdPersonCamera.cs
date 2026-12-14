using UnityEngine;

// Skill 21: Follow camera + obstacle handling
// Mouse = orbit around the player. A raycast pulls the camera in front of walls.
public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Target")]
    public Transform target;               // the Player
    public float targetHeight = 1.5f;      // look at the player's head, not the feet

    [Header("Orbit")]
    public float distance = 5f;
    public float mouseSensitivity = 3f;
    public float minPitch = -20f;
    public float maxPitch = 60f;
    public float startPitch = 10f;         // up-down angle at the start (lower = more over-the-shoulder)

    [Header("Obstacle")]
    public LayerMask obstacleMask = ~0;    // which layers block the camera
    public float wallOffset = 0.2f;        // keep the camera a bit in front of the wall
    public float returnSpeed = 5f;         // how fast the camera slides back out after a wall

    float yaw;                             // left-right angle
    float pitch;                           // up-down angle
    float smoothDistance;                  // the distance actually used this frame

    void Start()
    {
        yaw = transform.eulerAngles.y;
        pitch = startPitch;
        smoothDistance = distance;
        Cursor.lockState = CursorLockMode.Locked;   // hide the mouse while playing
    }

    void LateUpdate()   // after the player has moved this frame
    {
        if (target == null) return;
        if (Time.timeScale == 0f) return;    // result screen: camera stays still while clicking buttons

        // 1. Mouse input -> angles
        yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        // 2. Where the camera wants to be
        Vector3 pivot = target.position + Vector3.up * targetHeight;
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 direction = rotation * Vector3.back;          // behind the player
        float currentDistance = distance;

        // 3. Obstacle check: ray from the player to the camera
        RaycastHit hit;
        if (Physics.Raycast(pivot, direction, out hit, distance, obstacleMask, QueryTriggerInteraction.Ignore))
        {
            if (!hit.transform.IsChildOf(target))             // ignore the player itself
                currentDistance = hit.distance - wallOffset;
        }

        // 4. Smooth: move in instantly (never show the wall), slide back out slowly (no flicker)
        if (currentDistance < smoothDistance) smoothDistance = currentDistance;
        else smoothDistance = Mathf.Lerp(smoothDistance, currentDistance, returnSpeed * Time.deltaTime);

        // 5. Place and aim the camera
        transform.position = pivot + direction * smoothDistance;
        transform.LookAt(pivot);

        // Esc unlocks the mouse
        if (Input.GetKeyDown(KeyCode.Escape)) Cursor.lockState = CursorLockMode.None;
    }
}
