using UnityEngine;

/// <summary>
/// Taruh di scene Game (dan MainMenu kalau perlu) pada GameObject "SFXPlayer".
/// AudioSource-nya: Output = group SFX (MainMixer), Play On Awake = off.
/// Pemakaian dari script lain: SFXPlayer.Play(clip);
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class SFXPlayer : MonoBehaviour
{
    public static SFXPlayer Instance { get; private set; }

    [SerializeField] private AudioSource source;
    [Tooltip("Variasi pitch acak supaya suara berulang tidak monoton (0 = mati)")]
    [SerializeField, Range(0f, 0.3f)] private float pitchVariation = 0.08f;

    private void Awake()
    {
        Instance = this;
        if (source == null) source = GetComponent<AudioSource>();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // Static: aman dipanggil walau SFXPlayer tidak ada di scene
    public static void Play(AudioClip clip, float volume = 1f)
    {
        if (clip == null || Instance == null) return;
        Instance.source.pitch = 1f + Random.Range(-Instance.pitchVariation, Instance.pitchVariation);
        Instance.source.PlayOneShot(clip, volume);
    }
}