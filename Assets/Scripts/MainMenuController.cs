using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class MainMenuController : MonoBehaviour
{
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;
    public GameObject winMenuPanel;
    public GameObject loseMenuPanel;
    public GameObject gameMenuPanel;
    public GameObject pauseMenuPanel;
    public Transform collectiblesParent;

    public AudioSource musicSource;
    public Slider musicVolumeSlider;
    public AudioSource sfxSource;
    public AudioClip winSound;
    public AudioClip loseSound;

    public GameObject[] allEnemies;
    public TextMeshProUGUI enemyCountDisplay;
    private int selectedEnemyCount = 1;
    private Vector3[] enemyStartPositions;
    private Quaternion[] enemyStartRotations;

    public ParticleSystem winConfettiEffect;

    public GameObject gameEnvironment;

    public GameObject[] heartImages;

    private bool isPaused = false;

    void Start()
    {
        SaveEnemiesStartStates();

        float savedVolume = PlayerPrefs.GetFloat("MusicVolume", 0.5f);

        mainMenuPanel.SetActive(true);
        settingsPanel.SetActive(false);
        winMenuPanel.SetActive(false);
        loseMenuPanel.SetActive(false);
        gameMenuPanel.SetActive(false);
        pauseMenuPanel.SetActive(false);
        gameEnvironment.SetActive(false);

        DeactivateAllEnemies();
        UpdateEnemyCountText();

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        if (gameEnvironment.activeSelf && !winMenuPanel.activeSelf && !loseMenuPanel.activeSelf)
        {
            if (Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame)
            {
                if (isPaused)
                {
                    ResumeGame();
                }
                else
                {
                    PauseGame();
                }
            }
        }
    }

    private void SaveEnemiesStartStates()
    {
        enemyStartPositions = new Vector3[allEnemies.Length];
        enemyStartRotations = new Quaternion[allEnemies.Length];

        for (int i = 0; i < allEnemies.Length; i++)
        {
            if (allEnemies[i] != null)
            {
                enemyStartPositions[i] = allEnemies[i].transform.position;
                enemyStartRotations[i] = allEnemies[i].transform.rotation;
            }
        }
    }

    public void StartGame()
    {
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(false);
        winMenuPanel.SetActive(false);
        loseMenuPanel.SetActive(false);
        pauseMenuPanel.SetActive(false);

        gameEnvironment.SetActive(true);
        gameMenuPanel.SetActive(true);
        ResetCollectibles();

        ResetAndActivateEnemies();

        isPaused = false;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        ResetHearts();

        if (musicSource != null && !musicSource.isPlaying)
        {
            musicSource.Play();
        }
    }

    public void ResumeGame()
    {
        pauseMenuPanel.SetActive(false);
        gameMenuPanel.SetActive(true);
        Time.timeScale = 1f;
        isPaused = false;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void PauseGame()
    {
        pauseMenuPanel.SetActive(true);
        gameMenuPanel.SetActive(false);
        Time.timeScale = 0f;
        isPaused = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void ResetAndActivateEnemies()
    {
        for (int i = 0; i < allEnemies.Length; i++)
        {
            if (allEnemies[i] != null)
            {
                allEnemies[i].transform.position = enemyStartPositions[i];
                allEnemies[i].transform.rotation = enemyStartRotations[i];

                Rigidbody enemyRb = allEnemies[i].GetComponent<Rigidbody>();
                if (enemyRb != null)
                {
                    enemyRb.linearVelocity = Vector3.zero;
                    enemyRb.angularVelocity = Vector3.zero;
                }

                allEnemies[i].SetActive(i < selectedEnemyCount);
            }
        }
    }

    private void DeactivateAllEnemies()
    {
        foreach (GameObject enemy in allEnemies)
        {
            if (enemy != null) enemy.SetActive(false);
        }
    }

    public void OnEnemySliderChanged(float value)
    {
        selectedEnemyCount = (int)value;
        UpdateEnemyCountText();
    }

    private void UpdateEnemyCountText()
    {
        if (enemyCountDisplay != null)
            enemyCountDisplay.text = $"{selectedEnemyCount}";
    }

    public void OpenSettings()
    {
        mainMenuPanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void QuitGame() => Application.Quit();

    public void ShowWinMenu()
    {
        winMenuPanel.SetActive(true);
        gameMenuPanel.SetActive(false);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        pauseMenuPanel.SetActive(false);

        if (winConfettiEffect != null)
        {
            winConfettiEffect.Stop();
            winConfettiEffect.Play();
        }

        if (musicSource != null) musicSource.Stop();
        if (sfxSource != null && winSound != null) sfxSource.PlayOneShot(winSound);
    }

    public void ShowLoseMenu()
    {
        loseMenuPanel.SetActive(true);
        gameMenuPanel.SetActive(false);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        pauseMenuPanel.SetActive(false);

        if (musicSource != null) musicSource.Stop();
        if (sfxSource != null && loseSound != null) sfxSource.PlayOneShot(loseSound);
    }

    public void SetMusicVolume(float volume)
    {
        if (musicSource != null)
        {
            musicSource.volume = volume;
            PlayerPrefs.SetFloat("MusicVolume", volume);
        }
    }

    public void BackToMainMenu()
    {
        settingsPanel.SetActive(false);
        winMenuPanel.SetActive(false);
        loseMenuPanel.SetActive(false);
        gameMenuPanel.SetActive(false);
        gameEnvironment.SetActive(false);
        pauseMenuPanel.SetActive(false);
        DeactivateAllEnemies();

        mainMenuPanel.SetActive(true);
        Time.timeScale = 1f;
        isPaused = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (musicSource != null && !musicSource.isPlaying)
        {
            musicSource.Play();
        }
    }

    public void ResetHearts()
    {
        if (heartImages != null)
        {
            foreach (GameObject heart in heartImages)
                if (heart != null) heart.SetActive(true);
        }
    }

    private void ResetCollectibles()
    {
        if (collectiblesParent != null)
        {
            foreach (Transform child in collectiblesParent)
            {
                child.gameObject.SetActive(true);
            }
        }
    }

    public void UpdateHeartsUI(int currentHealth)
    {
        if (heartImages != null && currentHealth >= 0 && currentHealth < heartImages.Length)
            heartImages[currentHealth].SetActive(false);
    }
}