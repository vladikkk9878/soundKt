using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager2D : MonoBehaviour
{
    public static GameManager2D Instance;

    [Header("Звук и Distortion")]
    public AudioSource musicSource;
    public AudioSource pauseMusicSource;
    public AudioSource gameOverMusicSource;
    public AudioSource vfxSource;
    public AudioDistortionFilter distortionFilter;

    [Header("UI Паузы и Настроек (Уровень 4)")]
    public GameObject pausePanel;
    public Slider musicSlider;
    public Toggle musicToggle;
    public Slider vfxSlider;
    public Toggle vfxToggle;

    [Header("Жизни и Проигрыш (Уровень 5)")]
    public int lives = 3;
    public Image[] heartImages;
    public GameObject gameOverPanel;

    private bool isPaused = false;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    void Start()
    {
        LoadAudioSettings();
        UpdateLivesUI();

        if (pausePanel != null) pausePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        if (pauseMusicSource != null) pauseMusicSource.Stop();
        if (gameOverMusicSource != null) gameOverMusicSource.Stop();

        if (musicSlider != null) musicSlider.onValueChanged.AddListener(delegate { ApplyAndSaveAudio(); });
        if (musicToggle != null) musicToggle.onValueChanged.AddListener(delegate { ApplyAndSaveAudio(); });
        if (vfxSlider != null) vfxSlider.onValueChanged.AddListener(delegate { ApplyAndSaveAudio(); });
        if (vfxToggle != null) vfxToggle.onValueChanged.AddListener(delegate { ApplyAndSaveAudio(); });
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && lives > 0)
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        if (pausePanel != null) pausePanel.SetActive(isPaused);
        Time.timeScale = isPaused ? 0f : 1f;

        if (isPaused)
        {
            if (musicSource != null) musicSource.Pause();
            if (pauseMusicSource != null) pauseMusicSource.Play();
        }
        else
        {
            if (pauseMusicSource != null) pauseMusicSource.Stop();
            if (musicSource != null) musicSource.UnPause();
        }
    }

    public void ApplyAndSaveAudio()
    {
        float mVol = (musicToggle != null && musicToggle.isOn && musicSlider != null) ? musicSlider.value : 0f;
        float vVol = (vfxToggle != null && vfxToggle.isOn && vfxSlider != null) ? vfxSlider.value : 0f;

        if (musicSource != null) musicSource.volume = mVol;
        if (pauseMusicSource != null) pauseMusicSource.volume = mVol;
        if (gameOverMusicSource != null) gameOverMusicSource.volume = mVol;
        if (vfxSource != null) vfxSource.volume = vVol;

        if (musicSlider != null) PlayerPrefs.SetFloat("Music_Vol", musicSlider.value);
        if (musicToggle != null) PlayerPrefs.SetInt("Music_On", musicToggle.isOn ? 1 : 0);
        if (vfxSlider != null) PlayerPrefs.SetFloat("VFX_Vol", vfxSlider.value);
        if (vfxToggle != null) PlayerPrefs.SetInt("VFX_On", vfxToggle.isOn ? 1 : 0);
        PlayerPrefs.Save();
    }

    void LoadAudioSettings()
    {
        if (musicSlider != null) musicSlider.value = PlayerPrefs.GetFloat("Music_Vol", 1f);
        if (musicToggle != null) musicToggle.isOn = PlayerPrefs.GetInt("Music_On", 1) == 1;
        if (vfxSlider != null) vfxSlider.value = PlayerPrefs.GetFloat("VFX_Vol", 1f);
        if (vfxToggle != null) vfxToggle.isOn = PlayerPrefs.GetInt("VFX_On", 1) == 1;
        ApplyAndSaveAudio();
    }

    public void LoseLife()
    {
        if (lives <= 0) return;

        lives--;
        UpdateLivesUI();

        if (lives <= 0)
        {
            Time.timeScale = 0f;
            if (gameOverPanel != null) gameOverPanel.SetActive(true);

            if (musicSource != null) musicSource.Stop();
            if (pauseMusicSource != null) pauseMusicSource.Stop();
            if (gameOverMusicSource != null) gameOverMusicSource.Play();
        }
    }

    void UpdateLivesUI()
    {
        if (heartImages == null) return;

        for (int i = 0; i < heartImages.Length; i++)
        {
            if (heartImages[i] != null)
            {
                heartImages[i].enabled = (i < lives);
            }
        }
    }

    public void TriggerDistortion()
    {
        if (distortionFilter != null)
        {
            StopAllCoroutines();
            StartCoroutine(DistortionRoutine());
        }
    }

    IEnumerator DistortionRoutine()
    {
        distortionFilter.enabled = true;
        yield return new WaitForSeconds(0.4f);
        distortionFilter.enabled = false;
    }

    public void RestartScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}