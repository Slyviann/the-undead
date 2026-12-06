using UnityEngine;

/// <summary>
/// Peluru lurus ke kanan. Prefab perlu: Collider2D (Is Trigger) + Rigidbody2D (Kinematic).
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class Projectile : MonoBehaviour
{
    public float speed = 8f;
    public int damage = 10;
    public float lifetime = 4f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.position += Vector3.right * speed * Time.deltaTime;
    }

    [SerializeField] private AudioClip hitClip;
    void OnTriggerEnter2D(Collider2D other)
    {
        ZombieController zombie = other.GetComponentInParent<ZombieController>();
        if (zombie == null || zombie.IsDead) return;

        zombie.TakeDamage(damage);
        SFXPlayer.Play(hitClip, 0.5f);
        Destroy(gameObject);
    }
}
