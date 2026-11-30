using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

[Serializable]
public class SpawnGroup
{
    public ZombieController prefab;
    public int count = 3;
    public float interval = 3f;   // jeda antar zombie
}

[Serializable]
public class Wave
{
    public string name = "Wave";
    public List<SpawnGroup> groups = new List<SpawnGroup>();
}

/// <summary>
/// Menjalankan wave satu per satu. Wave selesai kalau semua zombie wave itu mati.
/// Menang kalau semua wave selesai; kalah dipanggil lewat GameOver().
/// </summary>
public class WaveManager : MonoBehaviour
{
    public static WaveManager Instance { get; private set; }

    [Header("Daftar Wave (isi di Inspector)")]
    public List<Wave> waves = new List<Wave>();

    [Header("Waktu")]
    public float startDelay = 10f;
    public float timeBetweenWaves = 8f;

    [Header("UI (opsional)")]
    public TMP_Text waveText;
    public GameObject winPanel;
    public GameObject losePanel;

    public int CurrentWave { get; private set; }

    int aliveInWave;
    bool gameEnded;
    readonly List<TurretDuration> activeTurrets = new List<TurretDuration>();

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    void Start()
    {
        StartCoroutine(RunWaves());
    }

    IEnumerator RunWaves()
    {
        yield return new WaitForSeconds(startDelay);

        for (int i = 0; i < waves.Count; i++)
        {
            CurrentWave = i + 1;
            UpdateUI();

            yield return StartCoroutine(SpawnWave(waves[i]));

            while (aliveInWave > 0 && !gameEnded) yield return null;
            if (gameEnded) yield break;

            NotifyWaveFinished();

            if (i < waves.Count - 1)
                yield return new WaitForSeconds(timeBetweenWaves);
        }

        Win();
    }

    IEnumerator SpawnWave(Wave wave)
    {
        foreach (SpawnGroup g in wave.groups)
        {
            for (int k = 0; k < g.count; k++)
            {
                if (gameEnded) yield break;
                SpawnZombie(g.prefab);
                yield return new WaitForSeconds(g.interval);
            }
        }
    }

    void SpawnZombie(ZombieController prefab)
    {
        GridManager grid = GridManager.Instance;
        int row = UnityEngine.Random.Range(0, grid.rows);

        Vector3 pos = grid.CellToWorld(row, 0);
        pos.x = grid.SpawnX;

        ZombieController z = Instantiate(prefab, pos, Quaternion.identity);
        z.row = row;

        aliveInWave++;
        z.OnDied += _ => aliveInWave--;
    }

    // ---------- Turret 2 wave ----------
    public void RegisterTurret(TurretDuration t)
    {
        if (!activeTurrets.Contains(t)) activeTurrets.Add(t);
    }

    public void UnregisterTurret(TurretDuration t)
    {
        activeTurrets.Remove(t);
    }

    void NotifyWaveFinished()
    {
        foreach (TurretDuration t in new List<TurretDuration>(activeTurrets))
        {
            if (t != null) t.OnWaveFinished();
        }
    }

    // ---------- Menang / Kalah ----------
    void Win()
    {
        if (gameEnded) return;
        gameEnded = true;
        if (winPanel != null) winPanel.SetActive(true);
        Debug.Log("MENANG!");
    }

    public void GameOver()
    {
        if (gameEnded) return;
        gameEnded = true;
        if (losePanel != null) losePanel.SetActive(true);
        Debug.Log("KALAH!");
        Time.timeScale = 0f;
    }

    /// <summary>Hubungkan ke tombol Restart.</summary>
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void UpdateUI()
    {
        if (waveText != null)
            waveText.text = "Wave " + CurrentWave + " / " + waves.Count;
    }
}
