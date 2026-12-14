using UnityEngine;

// Skill 17: the projectile itself
// Flies forward, stuns a drone on hit, disappears on anything else.
// Needs: Sphere Collider (Is Trigger) + Rigidbody (Is Kinematic).
public class EnergyShot : MonoBehaviour
{
    public float speed = 18f;
    public float lifeTime = 2f;
    public float stunSeconds = 4f;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.isTrigger) return;                       // ignore dark zones and pickups
        if (other.GetComponent<PlayerMovement>() != null) return;   // don't hit yourself

        DroneFSM drone = other.GetComponentInParent<DroneFSM>();
        if (drone != null) drone.Stun(stunSeconds);

        Destroy(gameObject);
    }
}
