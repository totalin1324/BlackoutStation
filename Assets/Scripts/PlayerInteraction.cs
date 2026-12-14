using UnityEngine;

// Skill 14: Raycast / Trigger interaction
// Raycast: press E while facing a switch or generator.
// Trigger: walk into a power cell to pick it up.
public class PlayerInteraction : MonoBehaviour
{
    [Header("Raycast")]
    public float interactDistance = 2.5f;
    public float interactRadius = 0.5f;   // thick ray: you don't have to face the switch exactly
    public float rayHeight = 0.5f;        // ray starts at chest height (pivot is the capsule center)
    public KeyCode interactKey = KeyCode.E;

    [Header("State (read by HUD)")]
    public int powerCells = 0;
    public string prompt = "";            // text shown on the HUD, e.g. "[E] Switch"

    void Update()
    {
        prompt = "";
        if (Time.timeScale == 0f) return;    // game over / clear screen: no interaction

        // 1. Cast a thick ray (sphere) forward from the player's chest
        Vector3 origin = transform.position + Vector3.up * rayHeight;
        RaycastHit hit;
        if (Physics.SphereCast(origin, interactRadius, transform.forward, out hit, interactDistance, ~0, QueryTriggerInteraction.Ignore))
        {
            // 2. What did we hit?
            WallSwitch wallSwitch = hit.collider.GetComponentInParent<WallSwitch>();
            Generator generator = hit.collider.GetComponentInParent<Generator>();

            if (wallSwitch != null)
            {
                prompt = "[E] Switch";
                if (Input.GetKeyDown(interactKey)) wallSwitch.Interact();
            }
            else if (generator != null && !generator.isRunning)
            {
                prompt = "[E] Generator (" + powerCells + "/" + generator.requiredCells + ")";
                if (Input.GetKeyDown(interactKey)) generator.TryActivate(this);
            }
        }

        Debug.DrawRay(origin, transform.forward * interactDistance, Color.cyan);
    }

    // 3. Trigger pickup: the power cell has a trigger collider
    void OnTriggerEnter(Collider other)
    {
        PowerCell cell = other.GetComponent<PowerCell>();
        if (cell != null)
        {
            powerCells++;
            SoundManager.Play(SoundManager.instance.pickup);
            Destroy(other.gameObject);
        }
    }
}
