using UnityEngine;

// Skill 13: Character Controller - third-person movement
// WASD = move (relative to camera), Left Shift = run, Space = jump
[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Speed")]
    public float walkSpeed = 3f;
    public float runSpeed = 6f;
    public float turnSpeed = 10f;      // how fast the body rotates toward the move direction

    [Header("Jump / Gravity")]
    public float jumpHeight = 1.2f;
    public float gravity = -20f;

    [Header("References")]
    public Transform cameraTransform;  // empty = Camera.main

    CharacterController controller;
    float verticalVelocity;            // y speed (gravity + jump)

    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (cameraTransform == null) cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        // 1. Read input
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 input = new Vector3(h, 0f, v).normalized;

        // 2. Convert input to camera-relative direction (flatten camera axes onto the ground)
        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();
        Vector3 moveDir = camForward * input.z + camRight * input.x;

        // 3. Rotate the body toward the move direction
        if (moveDir.sqrMagnitude > 0.01f)
        {
            Quaternion target = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, turnSpeed * Time.deltaTime);
        }

        // 4. Walk or run
        float speed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;

        // 5. Gravity and jump
        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;    // small push down keeps isGrounded stable

        if (controller.isGrounded && Input.GetButtonDown("Jump"))
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

        verticalVelocity += gravity * Time.deltaTime;

        // 6. Move
        Vector3 velocity = moveDir * speed + Vector3.up * verticalVelocity;
        controller.Move(velocity * Time.deltaTime);
    }
}
