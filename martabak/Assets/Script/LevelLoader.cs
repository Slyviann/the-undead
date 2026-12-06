using UnityEngine;

/// <summary>
/// Taruh di scene Game. Membaca GameSession.SelectedLevel lalu menerapkan LevelData
/// ke WaveManager dan CurrencyManager. Script ini harus berjalan SEBELUM WaveManager.Start()
/// (otomatis, karena kita pakai Awake + execution order di bawah).
/// </summary>
[DefaultExecutionOrder(-100)]
public class LevelLoader : MonoBehaviour
{
    [SerializeField] private LevelData[] levels;
    [SerializeField] private WaveManager waveManager;
    [SerializeField] private CurrencyManager currencyManager;

    public LevelData Current { get; private set; }

    private void Awake()
    {
        if (levels == null || levels.Length == 0)
        {
            Debug.LogError("LevelLoader: array levels masih kosong.");
            return;
        }

        int index = Mathf.Clamp(GameSession.SelectedLevel - 1, 0, levels.Length - 1);
        Current = levels[index];

        waveManager.waves = Current.waves;
        waveManager.startDelay = Current.startDelay;
        waveManager.timeBetweenWaves = Current.timeBetweenWaves;
        currencyManager.startingMeat = Current.startingMeat;
    }
}