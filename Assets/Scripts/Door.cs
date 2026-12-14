using UnityEngine;

// Skill 05: Interactive environment - a sliding door
// Open() is called by a WallSwitch or by PowerManager.
public class Door : MonoBehaviour
{
    public Vector3 openOffset = new Vector3(0f, -4.1f, 0f); // open = sink into the floor (stays out of the camera)
    public float speed = 2f;
    public bool isOpen = false;

    Vector3 closedPos;
    Vector3 openPos;

    void Start()
    {
        closedPos = transform.position;
        openPos = closedPos + openOffset;
    }

    void Update()
    {
        Vector3 target = isOpen ? openPos : closedPos;
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
    }

    public void Open()
    {
        if (!isOpen) SoundManager.Play(SoundManager.instance.door);
        isOpen = true;
    }

    public void Close()
    {
        isOpen = false;
    }

    public void Toggle()
    {
        isOpen = !isOpen;
    }
}
