using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject levelPanel;
    [SerializeField] private GameObject settingsPanel;

    private void Start()
    {
        ShowMain();
    }

    public void ShowMain()     { SetActivePanel(mainPanel); }
    public void ShowLevels()   { SetActivePanel(levelPanel); }
    public void ShowSettings() { SetActivePanel(settingsPanel); }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void SetActivePanel(GameObject target)
    {
        mainPanel.SetActive(target == mainPanel);
        levelPanel.SetActive(target == levelPanel);
        settingsPanel.SetActive(target == settingsPanel);
    }
}
