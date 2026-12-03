using UnityEngine;

public class SFXPlayer : MonoBehaviour
{
    public static SFXPlayer Instance;
    [SerializeField] private AudioSource source;

    void Awake() { Instance = this; }
    public void Play(AudioClip clip) { if (clip != null) source.PlayOneShot(clip); }
}