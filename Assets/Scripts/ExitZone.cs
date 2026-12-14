using UnityEngine;

// The escape point. Needs a Collider with "Is Trigger" checked.
// When the player walks in after the power is back on, the game is cleared.
public class ExitZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerMovement>() == null) return;
        if (PowerManager.instance == null || !PowerManager.instance.powerOn) return;   // no escape during the blackout

        if (GameFlow.instance != null) GameFlow.instance.Clear();
    }
}
