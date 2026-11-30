using UnityEngine;

/// <summary>
/// Turret aktif selama 2 wave sejak dipasang. Mendaftar sendiri ke WaveManager.
/// Pasang di prefab Turret (nanti, tahap Tools).
/// </summary>
public class TurretDuration : MonoBehaviour
{
    public int remainingWaves = 2;

    void Start()
    {
        if (WaveManager.Instance != null)
            WaveManager.Instance.RegisterTurret(this);
    }

    void OnDestroy()
    {
        if (WaveManager.Instance != null)
            WaveManager.Instance.UnregisterTurret(this);
    }

    public void OnWaveFinished()
    {
        remainingWaves--;
        if (remainingWaves <= 0)
        {
            Destroy(gameObject);
        }
    }
}
