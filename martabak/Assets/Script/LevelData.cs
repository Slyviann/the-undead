using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Data satu level. Buat asset lewat: klik kanan di Project > Create > Game > Level Data.
/// Memakai class Wave & SpawnGroup yang sudah ada di WaveManager.cs.
/// </summary>
[CreateAssetMenu(menuName = "Game/Level Data", fileName = "NewLevel")]
public class LevelData : ScriptableObject
{
    public string levelName = "Level";

    [Header("Ekonomi")]
    public int startingMeat = 50;

    [Header("Waktu")]
    public float startDelay = 10f;
    public float timeBetweenWaves = 8f;

    [Header("Wave")]
    public List<Wave> waves = new List<Wave>();
}