using UnityEngine;
using System.Collections;

// Skill 36: Dynamic lighting - one place that handles "power ON"
// Lights switch, doors open, dark zones disappear, drones get faster, alarm starts.
public class PowerManager : MonoBehaviour
{
    public static PowerManager instance;    // other scripts call PowerManager.instance.PowerOn()

    [Header("Lights")]
    public Light[] emergencyLights;         // blue, on during the blackout
    public Light[] mainLights;              // white, off during the blackout
    public Light[] alarmLights;             // red, blink after power on
    public float alarmBlinkTime = 0.5f;

    [Header("World")]
    public Door[] poweredDoors;             // doors that need power (e.g. the exit)
    public GameObject[] darkZones;          // hiding spots that vanish when the lights come on

    public bool powerOn = false;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        SetLights(emergencyLights, true);
        SetLights(mainLights, false);
        SetLights(alarmLights, false);
    }

    public void PowerOn()
    {
        if (powerOn) return;
        powerOn = true;

        // 1. Lights: blackout -> full power
        SetLights(emergencyLights, false);
        SetLights(mainLights, true);

        // 2. Doors that need power open
        foreach (Door door in poweredDoors)
            if (door != null) door.Open();

        // 3. No more shadows to hide in
        foreach (GameObject zone in darkZones)
            if (zone != null) zone.SetActive(false);

        // 4. Drones go on alert
        foreach (DroneFSM drone in FindObjectsByType<DroneFSM>())
            drone.OnPowerOn();

        // 5. Alarm (light + sound)
        StartCoroutine(AlarmBlink());
        if (SoundManager.instance != null) SoundManager.instance.PlayLoop(SoundManager.instance.alarmLoop);
    }

    IEnumerator AlarmBlink()
    {
        bool on = true;
        while (true)
        {
            SetLights(alarmLights, on);
            on = !on;
            yield return new WaitForSeconds(alarmBlinkTime);
        }
    }

    void SetLights(Light[] lights, bool on)
    {
        foreach (Light l in lights)
            if (l != null) l.enabled = on;
    }
}
