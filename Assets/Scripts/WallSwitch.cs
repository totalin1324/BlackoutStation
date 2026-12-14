using UnityEngine;

// Skill 05: Interactive environment - a wall switch that opens a door
public class WallSwitch : MonoBehaviour
{
    public Door targetDoor;
    public Light indicator;                 // small light on the switch (optional)
    public Color offColor = Color.red;
    public Color onColor = Color.green;

    bool used = false;

    void Start()
    {
        if (indicator != null) indicator.color = offColor;
    }

    // Called by PlayerInteraction when the player presses E
    public void Interact()
    {
        if (used) return;
        used = true;
        SoundManager.Play(SoundManager.instance.switchClick);

        if (targetDoor != null) targetDoor.Open();
        if (indicator != null) indicator.color = onColor;
    }
}
