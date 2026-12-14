using UnityEngine;

// Skill 17: Projectile - fire an energy shot with the left mouse button
// Ammo is limited so stealth stays the main way through (value is temporary, tune in playtest).
public class PlayerShooter : MonoBehaviour
{
    public GameObject energyShotPrefab;  // a prefab, or a hidden (inactive) template object in the scene
    public Transform firePoint;          // where the shot spawns (in front of the player)
    public Transform aimCamera;          // shots fly where the camera looks
    public int ammo = 3;                 // TEMPORARY value
    public float fireCooldown = 0.5f;

    float nextFireTime = 0f;

    void Start()
    {
        if (aimCamera == null) aimCamera = Camera.main.transform;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && ammo > 0 && Time.time >= nextFireTime && Time.timeScale > 0f)
        {
            Fire();
        }
    }

    void Fire()
    {
        ammo--;
        SoundManager.Play(SoundManager.instance.shot);
        nextFireTime = Time.time + fireCooldown;

        // Aim: camera forward, flattened a little so shots don't hit the floor right away
        Vector3 dir = aimCamera.forward;
        dir.y = Mathf.Clamp(dir.y, -0.2f, 0.5f);

        GameObject shot = Instantiate(energyShotPrefab, firePoint.position, Quaternion.LookRotation(dir));
        shot.SetActive(true);   // the template is inactive, so switch the copy on
    }
}
