using UnityEngine;

// Skill 45: Checkpoint / respawn
// The start point is the first checkpoint. A restored generator becomes the next one.
public class RespawnManager : MonoBehaviour
{
    public static RespawnManager instance;

    public Transform player;
    public Transform checkpoint;          // current respawn point
    public float fallLimitY = -10f;       // falling below this also respawns
    public int deaths = 0;                // every respawn (caught + fell)
    public int caught = 0;                // only caught by a drone -> counts toward game over

    void Awake()
    {
        instance = this;
    }

    void Update()
    {
        if (player.position.y < fallLimitY) Respawn(false);   // falling is not "caught"
    }

    public void SetCheckpoint(Transform newPoint)
    {
        checkpoint = newPoint;
    }

    // caughtByDrone = true when a drone catches the player (DroneFSM calls Respawn())
    public void Respawn(bool caughtByDrone = true)
    {
        deaths++;
        if (caughtByDrone)
        {
            caught++;
            SoundManager.Play(SoundManager.instance.caught);
        }

        // CharacterController overrides position, so turn it off while teleporting
        CharacterController cc = player.GetComponent<CharacterController>();
        cc.enabled = false;
        player.position = checkpoint.position;
        player.rotation = checkpoint.rotation;
        cc.enabled = true;

        // Drones forget the player and go back to patrolling
        foreach (DroneFSM drone in FindObjectsByType<DroneFSM>())
            drone.ResetDrone();

        // Too many catches -> game over
        if (caughtByDrone && GameFlow.instance != null) GameFlow.instance.OnPlayerCaught(caught);
    }
}
