using UnityEngine;

/// <summary>
/// Sprite berubah warna makin gelap kemerahan saat HP berkurang.
/// Pasang di Barrier (atau unit lain yang punya Health) sebagai tanda kerusakan.
/// </summary>
[RequireComponent(typeof(Health))]
public class HealthTint : MonoBehaviour
{
    public SpriteRenderer target;   // kosong = otomatis cari Sprite Renderer
    public Color damagedColor = new Color(0.55f, 0.3f, 0.3f, 1f);

    Health health;

    void Awake()
    {
        health = GetComponent<Health>();
        if (target == null) target = GetComponentInChildren<SpriteRenderer>();
    }

    void Update()
    {
        if (target == null || health.maxHP <= 0) return;

        float ratio = Mathf.Clamp01((float)health.CurrentHP / health.maxHP);
        target.color = Color.Lerp(damagedColor, Color.white, ratio);
    }
}