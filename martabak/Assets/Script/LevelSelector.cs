using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class LevelSelector : MonoBehaviour
{
    [System.Serializable]
    public class LevelButton
    {
        public Button button;
        public TMP_Text label;
        public GameObject lockIcon;   // opsional
        public string sceneName;      // nama scene, harus ada di Build Settings
    }

    [SerializeField] private LevelButton[] levels;

    private const string UnlockedKey = "UnlockedLevel";

    private void OnEnable()
    {
        RefreshButtons();
    }

    private void RefreshButtons()
    {
        // Level 1 (index 0) selalu terbuka
        int unlocked = PlayerPrefs.GetInt(UnlockedKey, 1);

        for (int i = 0; i < levels.Length; i++)
        {
            bool isUnlocked = (i + 1) <= unlocked;
            int index = i; // hindari masalah closure

            levels[i].label.text = (i + 1).ToString();
            levels[i].button.interactable = isUnlocked;
            if (levels[i].lockIcon != null)
                levels[i].lockIcon.SetActive(!isUnlocked);

            levels[i].button.onClick.RemoveAllListeners();
            levels[i].button.onClick.AddListener(() => LoadLevel(index));
        }
    }

    private void LoadLevel(int index)
    {
        GameSession.SelectedLevel = index + 1;
        SceneManager.LoadScene("Game");
    }

    // Panggil ini dari scene level saat pemain menang
    public static void UnlockNextLevel(int currentLevelNumber)
    {
        int unlocked = PlayerPrefs.GetInt(UnlockedKey, 1);
        if (currentLevelNumber + 1 > unlocked)
        {
            PlayerPrefs.SetInt(UnlockedKey, currentLevelNumber + 1);
            PlayerPrefs.Save();
        }
    }

    // Untuk testing
    [ContextMenu("Reset Progress")]
    public void ResetProgress()
    {
        PlayerPrefs.DeleteKey(UnlockedKey);
        RefreshButtons();
    }
}
