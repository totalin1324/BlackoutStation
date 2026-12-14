using UnityEngine;

// Skill 28: Finite State Machine
// Patrol -> Suspicious -> Chase -> Search -> Patrol   (+ Stunned by the energy shot, + shut down on power on)
public class DroneFSM : MonoBehaviour
{
    public enum State { Patrol, Suspicious, Search, Chase, Stunned }   // order = alert level
    public State state = State.Patrol;

    [Header("Timers")]
    public float timeToSpot = 1f;         // seconds of seeing the player before chasing
    public float searchTime = 4f;         // how long to look around the last known spot
    public float catchDistance = 1.3f;
    public float powerOnSpeedBoost = 1.5f;
    public bool shutDownOnPowerOn = false;   // true = this drone switches off when the power comes back
    public float alarmSearchTime = 10f;      // other drones hear the alarm and search this long

    [Header("Flashlight colors")]
    public Color patrolColor = new Color(1f, 0.9f, 0.6f);
    public Color suspiciousColor = new Color(1f, 0.6f, 0.1f);
    public Color chaseColor = Color.red;

    DroneSensor sensor;
    DroneMovement movement;
    float timer;                // used by Suspicious, Search and Stunned
    Vector3 lastKnownPos;
    bool shutDown = false;

    void Start()
    {
        sensor = GetComponent<DroneSensor>();
        movement = GetComponent<DroneMovement>();
        ChangeState(State.Patrol);
    }

    void Update()
    {
        if (shutDown) return;

        // A player the drone can't walk to (e.g. outside its room) counts as "not seen"
        bool sees = sensor.CanSeePlayer() && movement.CanReach(sensor.player.position);
        if (sees) lastKnownPos = sensor.player.position;

        switch (state)
        {
            case State.Patrol:
                movement.Patrol();
                if (sees) ChangeState(State.Suspicious);
                break;

            case State.Suspicious:
                movement.Stop();
                movement.FaceTowards(lastKnownPos, 4f);
                timer += sees ? Time.deltaTime : -Time.deltaTime;   // fills while seen, drains while not
                if (timer >= timeToSpot) ChangeState(State.Chase);
                else if (timer <= -1f) ChangeState(State.Patrol);
                break;

            case State.Chase:
                movement.MoveTo(lastKnownPos, true);
                if (Vector3.Distance(transform.position, sensor.player.position) < catchDistance)
                    RespawnManager.instance.Respawn();
                else if (!sees && movement.Arrived()) ChangeState(State.Search);
                break;

            case State.Search:
                movement.MoveTo(lastKnownPos, false);
                transform.Rotate(0f, 90f * Time.deltaTime, 0f);     // look around
                timer -= Time.deltaTime;
                if (sees) ChangeState(State.Chase);
                else if (timer <= 0f) ChangeState(State.Patrol);
                break;

            case State.Stunned:
                timer -= Time.deltaTime;
                if (timer <= 0f) ChangeState(State.Search);
                break;
        }
    }

    void ChangeState(State next)
    {
        if (next == State.Chase && state != State.Chase) SoundManager.Play(SoundManager.instance.spotted);
        state = next;
        timer = 0f;
        if (next == State.Search) timer = searchTime;

        // Flashlight shows the state
        Light light = sensor.flashlight;
        if (light == null) return;
        light.enabled = next != State.Stunned;
        if (next == State.Patrol) light.color = patrolColor;
        if (next == State.Suspicious || next == State.Search) light.color = suspiciousColor;
        if (next == State.Chase) light.color = chaseColor;
    }

    // Called by EnergyShot
    public void Stun(float seconds)
    {
        ChangeState(State.Stunned);
        timer = seconds;
        movement.Stop();
    }

    // Called by PowerManager
    public void OnPowerOn()
    {
        if (shutDownOnPowerOn)
        {
            // Room drone: stop where it is and turn the flashlight off
            shutDown = true;
            movement.Stop();
            if (sensor.flashlight != null) sensor.flashlight.enabled = false;
            return;
        }
        movement.speedMultiplier = powerOnSpeedBoost;

        // The alarm gives the player away: head for where the player is right now
        lastKnownPos = sensor.player.position;
        ChangeState(State.Search);
        timer = alarmSearchTime;
    }

    // Called by RespawnManager after the player is caught
    public void ResetDrone()
    {
        if (shutDown) return;
        movement.ResetRoute();
        ChangeState(State.Patrol);
    }
}
