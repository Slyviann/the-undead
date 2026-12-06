using UnityEngine;

/// <summary>
/// Troop menembak otomatis kalau ada zombie di barisnya (lane) dan masih dalam jangkauan.
/// Statistik diatur dari Inspector, jadi satu script bisa dipakai Gunner/Marksman/Shotgun
/// dengan angka berbeda.
/// </summary>
[RequireComponent(typeof(Health), typeof(GridUnit))]
public class TroopController : MonoBehaviour
{
    [Header("Statistik")]
    public float fireRate = 1f;        // tembakan per detik
    public int damage = 10;
    public float rangeInCells = 9f;    // jangkauan dalam satuan petak

    [Header("Referensi")]
    public Projectile projectilePrefab;
    public Transform firePoint;        // opsional; kosong = posisi troop

    GridUnit unit;
    float cooldown;

    void Awake()
    {
        unit = GetComponent<GridUnit>();
    }

    void Update()
    {
        cooldown -= Time.deltaTime;
        if (cooldown > 0f) return;
        if (!HasTargetInLane()) return;

        Shoot();
        cooldown = 1f / fireRate;
    }

    bool HasTargetInLane()
    {
        float maxDist = rangeInCells * GridManager.Instance.cellSize;

        foreach (ZombieController z in ZombieController.Alive)
        {
            if (z.IsDead || z.row != unit.row) continue;

            float dx = z.transform.position.x - transform.position.x;
            if (dx > -0.1f && dx <= maxDist) return true;
        }
        return false;
    }

    [SerializeField] private AudioClip shootClip;

    void Shoot()
    {
        Vector3 pos = firePoint != null ? firePoint.position : transform.position;
        Projectile p = Instantiate(projectilePrefab, pos, Quaternion.identity);
        p.damage = damage;
        SFXPlayer.Play(shootClip, 0.7f);
    }
}
