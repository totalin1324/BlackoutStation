using UnityEngine;

// Skill 14 + 45: the generator takes power cells, turns the power on,
// and becomes the new checkpoint.
public class Generator : MonoBehaviour
{
    public int requiredCells = 2;
    public Transform respawnPoint;     // where the player comes back after being caught
    public Light statusLight;          // red = off, green = running
    public bool isRunning = false;

    void Start()
    {
        if (statusLight != null) statusLight.color = Color.red;
    }

    public void TryActivate(PlayerInteraction player)
    {
        if (isRunning) return;
        if (player.powerCells < requiredCells) return;   // not enough cells yet

        player.powerCells -= requiredCells;
        isRunning = true;
        SoundManager.Play(SoundManager.instance.powerOn);
        if (statusLight != null) statusLight.color = Color.green;

        // 1. Power on the whole station
        if (PowerManager.instance != null) PowerManager.instance.PowerOn();

        // 2. Save the checkpoint
        if (RespawnManager.instance != null && respawnPoint != null)
            RespawnManager.instance.SetCheckpoint(respawnPoint);
    }
}
