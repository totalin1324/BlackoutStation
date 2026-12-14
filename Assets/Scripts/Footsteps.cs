using UnityEngine;

// Footstep sound while the player is moving on the ground.
// Faster movement (running) = shorter time between steps.
public class Footsteps : MonoBehaviour
{
    public AudioSource source;
    public AudioClip stepClip;
    public float walkInterval = 0.5f;
    public float runInterval = 0.32f;
    public float runSpeed = 4.5f;          // same threshold as PlayerAnimation

    CharacterController controller;
    float timer;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        Vector3 v = controller.velocity;
        float speed = new Vector3(v.x, 0f, v.z).magnitude;

        if (!controller.isGrounded || speed < 0.1f)
        {
            timer = 0f;                    // first step plays right away next time
            return;
        }

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            source.pitch = Random.Range(0.9f, 1.1f);   // small variation so it doesn't sound robotic
            source.PlayOneShot(stepClip);
            timer = speed >= runSpeed ? runInterval : walkInterval;
        }
    }
}
