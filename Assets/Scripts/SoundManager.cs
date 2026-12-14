using UnityEngine;

// Sound: one place that plays every sound effect and the background loop.
// Other scripts call: SoundManager.Play(SoundManager.instance.pickup);
// The play scene must contain one SoundManager object (instance is used to read the clip).
public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    [Header("Audio Sources")]
    public AudioSource sfxSource;          // one-shot effects
    public AudioSource loopSource;         // background hum, later the alarm

    [Header("Loops")]
    public AudioClip ambientHum;           // blackout
    public AudioClip alarmLoop;            // after power on

    [Header("Effects")]
    public AudioClip pickup;
    public AudioClip switchClick;
    public AudioClip door;
    public AudioClip powerOn;
    public AudioClip spotted;
    public AudioClip shot;
    public AudioClip caught;
    public AudioClip clear;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        PlayLoop(ambientHum);
    }

    // Static helper: skips safely if a clip slot was left empty in the Inspector
    public static void Play(AudioClip clip)
    {
        if (instance == null || clip == null) return;
        instance.sfxSource.PlayOneShot(clip);
    }

    public void PlayLoop(AudioClip clip)
    {
        loopSource.clip = clip;
        loopSource.loop = true;
        loopSource.Play();
    }
}
