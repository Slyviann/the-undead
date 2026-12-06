using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private LevelData[] levels;   // satu asset per level
    private LevelData current;

    private void Start()
    {
        int index = Mathf.Clamp(GameSession.SelectedLevel - 1, 0, levels.Length - 1);
        current = levels[index];
        // pakai current: uang awal, daftar gelombang, dll
    }

    public void OnLevelWon()
    {
        LevelSelector.UnlockNextLevel(GameSession.SelectedLevel);
        // tampilkan panel menang
    }
}