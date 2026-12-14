using UnityEngine;

// Skill 31: Animator - plays Idle / Walk / Run on the Mixamo character
// Reads how fast the player is really moving and cross-fades to the matching state.
public class PlayerAnimation : MonoBehaviour
{
    public Animator animator;            // on the Y Bot model (child of Player)
    public float walkThreshold = 0.1f;   // slower than this = Idle
    public float runThreshold = 4.5f;    // faster than this = Run
    public float fadeTime = 0.15f;       // blend time between animations

    CharacterController controller;
    string currentState = "";

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // Horizontal speed only (ignore falling / jumping)
        Vector3 v = controller.velocity;
        v.y = 0f;
        float speed = v.magnitude;

        if (speed < walkThreshold) Play("Idle");
        else if (speed < runThreshold) Play("Walk");
        else Play("Run");
    }

    // Only start a fade when the state actually changes
    void Play(string state)
    {
        if (state == currentState) return;
        currentState = state;
        animator.CrossFade(state, fadeTime);
    }
}
