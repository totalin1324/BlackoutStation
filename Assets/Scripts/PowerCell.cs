using UnityEngine;

// Skill 14 (helper): a pickup. PlayerInteraction counts it in OnTriggerEnter.
// Needs a Collider with "Is Trigger" checked.
public class PowerCell : MonoBehaviour
{
    public float spinSpeed = 90f;     // degrees per second
    public float bobHeight = 0.15f;
    public float bobSpeed = 2f;

    Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f);
        transform.position = startPos + Vector3.up * Mathf.Sin(Time.time * bobSpeed) * bobHeight;
    }
}
