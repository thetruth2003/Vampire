using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [Header("Scene Names (Build Settings'teki isimle birebir)")]
    [SerializeField] private string gameSceneName = "SampleScene";
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Header("UI - Options/Mute (MainMenu'de bağla)")]
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private Toggle muteToggle;
    [SerializeField] private GameObject muteBadge;

    [Header("UI - Score Texts (MainMenu ve/veya Dead Panel'de bağla)")]
    [SerializeField] private Text currentScoreText;  // "Deaths: X"
    [SerializeField] private Text bestScoreText;     // "Best: Y"

    [Header("UI - Game Over (Gameplay scene'inde bağla)")]
    [SerializeField] private GameObject deadPanel;   // Ölünce açılacak panel

    [Header("UI - Pause (Gameplay scene'inde bağla)")]
    [SerializeField] private GameObject pausePanel;  // ESC ile açılacak panel

    private bool isPaused = false;

    private void Start()
    {
        EnsureAudioManager();
        EnsureDeathCounter();

        // Main menu UI init
        if (optionsPanel != null) optionsPanel.SetActive(false);

        bool muted = AudioManager.Instance.IsMuted;

        if (muteToggle != null)
        {
            muteToggle.SetIsOnWithoutNotify(muted);
            muteToggle.onValueChanged.RemoveAllListeners();
            muteToggle.onValueChanged.AddListener(OnMuteToggleChanged);
        }

        if (muteBadge != null) muteBadge.SetActive(muted);

        // Gameplay UI init
        if (deadPanel != null) deadPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);

        isPaused = false;

        RefreshScoreTexts();
    }

    private void Update()
    {
        // Score text sürekli güncel kalsın (isteğe bağlı, ama sen "görelim" diyorsun)
        RefreshScoreTexts();

        // ESC ile Pause / Resume
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // Dead ekrandayken pause açmaya çalışma
            if (deadPanel != null && deadPanel.activeSelf) return;

            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }

    private void EnsureAudioManager()
    {
        if (AudioManager.Instance != null) return;
        var go = new GameObject("AudioManager");
        go.AddComponent<AudioManager>();
    }

    private void EnsureDeathCounter()
    {
        if (DeathCounter.Instance != null) return;
        var go = new GameObject("DeathCounter");
        go.AddComponent<DeathCounter>();
    }

    private void RefreshScoreTexts()
    {
        if (DeathCounter.Instance == null) return;

        if (currentScoreText != null)
            currentScoreText.text = $"Deaths: {DeathCounter.Instance.Deaths}";

        if (bestScoreText != null)
            bestScoreText.text = $"Best: {DeathCounter.Instance.Best}";
    }

    // -------------------- MAIN MENU BUTTONS --------------------

    public void StartGame()
    {
        EnsureDeathCounter();

        // Yeni run: current sıfır, best kalır
        DeathCounter.Instance.StartNewRun();

        Time.timeScale = 1f;
        isPaused = false;

        SceneManager.LoadScene(gameSceneName);
    }

    public void ToggleOptions()
    {
        if (optionsPanel == null) return;
        optionsPanel.SetActive(!optionsPanel.activeSelf);
    }

    private void OnMuteToggleChanged(bool isOn)
    {
        AudioManager.Instance.SetMute(isOn);
        if (muteBadge != null) muteBadge.SetActive(isOn);
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // -------------------- GAME OVER --------------------

    // Player öldüğünde bunu çağır (Dead panel aç + freeze)
    public void GameOverShow()
    {
        // Pause açıksa kapat
        if (pausePanel != null) pausePanel.SetActive(false);
        isPaused = false;

        if (deadPanel != null)
            deadPanel.SetActive(true);

        RefreshScoreTexts();

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        Time.timeScale = 0f;
    }

    // Dead Panel Button: Retry
    public void Retry()
    {
        Time.timeScale = 1f;
        isPaused = false;

        EnsureDeathCounter();
        DeathCounter.Instance.StartNewRun(); // current sıfır, best kalır

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Dead Panel Button: Back To Main Menu
    public void BackToMainMenu()
    {
        Time.timeScale = 1f;
        isPaused = false;

        SceneManager.LoadScene(mainMenuSceneName);
    }

    // -------------------- PAUSE --------------------

    // Pause Panel Button: Resume (istersen butona bağla)
    public void ResumeGame()
    {
        if (pausePanel != null) pausePanel.SetActive(false);

        isPaused = false;
        Time.timeScale = 1f;
    }

    // ESC ile de çağrılıyor
    public void PauseGame()
    {
        if (pausePanel != null) pausePanel.SetActive(true);

        isPaused = true;
        Time.timeScale = 0f;
    }

    // Pause Panel Button: Back To Main Menu
    public void PauseBackToMainMenu()
    {
        Time.timeScale = 1f;
        isPaused = false;

        SceneManager.LoadScene(mainMenuSceneName);
    }
}