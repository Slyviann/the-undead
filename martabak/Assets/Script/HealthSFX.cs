using UnityEngine;

/// <summary>
/// Suara saat objek ber-Health terkena damage dan saat hancur.
/// Pasang di prefab Barrier (atau unit lain). Clip diisi per prefab di Inspector.
/// Membutuhkan SFXPlayer di scene.
/// </summary>
[RequireComponent(typeof(Health))]
public class HealthSFX : MonoBehaviour
{
    [SerializeField] private AudioClip hitClip;
    [SerializeField] private AudioClip destroyClip;
    [SerializeField, Range(0f, 1f)] private float hitVolume = 0.5f;
    [SerializeField, Range(0f, 1f)] private float destroyVolume = 0.8f;
    [Tooltip("Jeda minimum antar suara hit, supaya tidak menumpuk saat banyak zombie menyerang")]
    [SerializeField] private float hitCooldown = 0.15f;

    private Health health;
    private float lastHitTime = -999f;

    private void Awake()
    {
        health = GetComponent<Health>();
        health.OnDamaged += HandleDamaged;
        health.OnDied += HandleDied;
    }

    private void OnDestroy()
    {
        if (health == null) return;
        health.OnDamaged -= HandleDamaged;
        health.OnDied -= HandleDied;
    }

    private void HandleDamaged(Health h)
    {
        if (Time.time - lastHitTime < hitCooldown) return;
        lastHitTime = Time.time;
        SFXPlayer.Play(hitClip, hitVolume);
    }

    private void HandleDied(Health h)
    {
        SFXPlayer.Play(destroyClip, destroyVolume);
    }
}