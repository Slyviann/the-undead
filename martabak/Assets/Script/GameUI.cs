using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Mengatur notifikasi (banner wave), panel Menang, panel Kalah, dan menu Pause.
/// Semua field opsional: yang kosong dilewati.
/// </summary>
public class GameUI : MonoBehaviour
{
    [Header("Banner notifikasi")]
    public CanvasGroup bannerGroup;   // untuk fade in/out
    public TMP_Text bannerText;
    public float bannerHoldTime = 1.5f;
    public float bannerFadeTime = 0.5f;

    [Header("Panel (dimatikan otomatis saat mulai)")]
    public GameObject pausePanel;
    public GameObject winPanel;
    public GameObject losePanel;

    bool gameEnded;
    Coroutine bannerRoutine;

    public bool IsPaused => pausePanel != null && pausePanel.activeSelf;

    void Start()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
        if (bannerGroup != null) bannerGroup.alpha = 0f;

        WaveManager wm = WaveManager.Instance;
        if (wm != null)
        {
            wm.OnWaveStarted += HandleWaveStarted;
            wm.OnWon += HandleWon;
            wm.OnLost += HandleLost;
        }
    }

    void OnDestroy()
    {
        WaveManager wm = WaveManager.Instance;
        if (wm != null)
        {
            wm.OnWaveStarted -= HandleWaveStarted;
            wm.OnWon -= HandleWon;
            wm.OnLost -= HandleLost;
        }
    }

    void Update()
    {
        if (!gameEnded && PausePressed())
            TogglePause();
    }

    // ---------- Event dari WaveManager ----------
    // Nomor wave sudah tampil di HUD, jadi banner hanya untuk wave terakhir.
    void HandleWaveStarted(int wave, int total)
    {
        if (wave == total) ShowBanner("FINAL WAVE!");
    }

    void HandleWon()
    {
        gameEnded = true;
        HideBanner();
        if (winPanel != null) winPanel.SetActive(true);
    }

    void HandleLost()
    {
        gameEnded = true;
        HideBanner();
        if (losePanel != null) losePanel.SetActive(true);
    }

    // ---------- Banner ----------
    public void ShowBanner(string message)
    {
        if (bannerGroup == null || bannerText == null) return;
        if (bannerRoutine != null) StopCoroutine(bannerRoutine);
        bannerRoutine = StartCoroutine(BannerRoutine(message));
    }

    void HideBanner()
    {
        if (bannerRoutine != null) StopCoroutine(bannerRoutine);
        if (bannerGroup != null) bannerGroup.alpha = 0f;
    }

    IEnumerator BannerRoutine(string message)
    {
        bannerText.text = message;
        bannerGroup.alpha = 1f;

        yield return new WaitForSecondsRealtime(bannerHoldTime);

        float t = 0f;
        while (t < bannerFadeTime)
        {
            t += Time.unscaledDeltaTime;
            bannerGroup.alpha = 1f - t / bannerFadeTime;
            yield return null;
        }
        bannerGroup.alpha = 0f;
    }

    // ---------- Pause / Resume / Restart (hubungkan ke tombol) ----------
    public void TogglePause()
    {
        if (IsPaused) Resume();
        else Pause();
    }

    public void Pause()
    {
        if (gameEnded) return;
        if (pausePanel != null) pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    /// <summary>
    /// Sementara: keluar dari game (di editor: stop Play).
    /// Nanti diganti jadi kembali ke scene Main Menu.
    /// </summary>
    public void Quit()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
        // Nanti: SceneManager.LoadScene("MainMenu");
    }

    static bool PausePressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }
}