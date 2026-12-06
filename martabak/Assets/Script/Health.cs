using System;
using UnityEngine;

/// <summary>HP generik untuk Troop, Zombie, Barrier, dll.</summary>
public class Health : MonoBehaviour
{
    public int maxHP = 100;
    public bool destroyOnDeath = true;

    public int CurrentHP { get; private set; }
    public bool IsDead { get; private set; }

    public event Action<Health> OnDied;
    public event Action<Health> OnDamaged;
    void Awake()
    {
        CurrentHP = maxHP;
    }

    public void TakeDamage(int amount)
    {
        if (IsDead) return;

        CurrentHP -= amount;
        if (CurrentHP <= 0)
        {
            CurrentHP = 0;
            IsDead = true;
            OnDied?.Invoke(this);
            if (destroyOnDeath) Destroy(gameObject);
        }
    }

}
