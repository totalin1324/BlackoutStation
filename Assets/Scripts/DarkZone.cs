using UnityEngine;

// Skill 26 (helper): a dark area placed in the level.
// While the player is inside, drones can only see them from closer.
// Needs a Box Collider with "Is Trigger" checked.
public class DarkZone : MonoBehaviour
{
    public static int playersInside = 0;              // how many dark zones the player is in
    public static bool PlayerInDark { get { return playersInside > 0; } }

    bool playerHere = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlayerMovement>() != null && !playerHere)
        {
            playerHere = true;
            playersInside++;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<PlayerMovement>() != null && playerHere)
        {
            playerHere = false;
            playersInside--;
        }
    }

    // When the power comes on, PowerManager turns this object off
    void OnDisable()
    {
        if (playerHere)
        {
            playerHere = false;
            playersInside--;
        }
    }
}
