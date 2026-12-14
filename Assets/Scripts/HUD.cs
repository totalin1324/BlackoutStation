using UnityEngine;
using UnityEngine.UI;

// Skill 41: HUD - shows power cells, ammo, drone alert level, power state, the E prompt, and catches left
public class HUD : MonoBehaviour
{
    [Header("Data sources")]
    public PlayerInteraction interaction;
    public PlayerShooter shooter;

    [Header("UI Text")]
    public Text cellsText;
    public Text ammoText;
    public Text alertText;
    public Text powerText;
    public Text promptText;
    public Text caughtText;

    public Color textColor = Color.white;

    void Start()
    {
        // Same readable color for every label (alertText changes color later by alert level)
        cellsText.color = textColor;
        ammoText.color = textColor;
        powerText.color = textColor;
        promptText.color = textColor;
        caughtText.color = textColor;
    }

    void Update()
    {
        cellsText.text = "POWER CELLS  " + interaction.powerCells;
        ammoText.text = "ENERGY SHOTS  " + shooter.ammo;
        promptText.text = interaction.prompt;

        // Catches so far / catches allowed before game over
        if (RespawnManager.instance != null && GameFlow.instance != null)
            caughtText.text = "CAUGHT  " + RespawnManager.instance.caught + " / " + GameFlow.instance.maxCaught;

        // Highest alert among all drones
        DroneFSM.State highest = DroneFSM.State.Patrol;
        foreach (DroneFSM drone in FindObjectsByType<DroneFSM>())
            if (drone.state > highest && drone.state != DroneFSM.State.Stunned) highest = drone.state;

        if (highest == DroneFSM.State.Chase) { alertText.text = "! SPOTTED"; alertText.color = Color.red; }
        else if (highest == DroneFSM.State.Suspicious || highest == DroneFSM.State.Search) { alertText.text = "? SUSPICIOUS"; alertText.color = Color.yellow; }
        else { alertText.text = DarkZone.PlayerInDark ? "HIDDEN" : "UNSEEN"; alertText.color = textColor; }

        // Power state, blinking after power on
        bool powerOn = PowerManager.instance != null && PowerManager.instance.powerOn;
        if (powerOn)
        {
            powerText.text = "POWER ON - ALARM";
            powerText.enabled = Mathf.FloorToInt(Time.time * 2f) % 2 == 0;
        }
        else
        {
            powerText.text = "BLACKOUT";
            powerText.enabled = true;
        }
    }
}
