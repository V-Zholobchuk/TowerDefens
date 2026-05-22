using UnityEngine;
using UnityEngine.SceneManagement;

public class GameUIManager : MonoBehaviour
{
    public static GameUIManager instance;

    [Header("Вікна гри")]
    public GameObject victoryPanel;
    public GameObject defeatPanel;
    public GameObject pausePanel; // --- НОВЕ: Панель паузи ---

    void Awake()
    {
        instance = this;
    }

    public void ShowDefeat()
    {
        defeatPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ShowVictory()
    {
        victoryPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    // --- НОВІ ФУНКЦІЇ ДЛЯ ПАУЗИ ---

    public void PauseGame()
    {
        pausePanel.SetActive(true); // Показуємо меню паузи
        Time.timeScale = 0f;        // Зупиняємо час
    }

    public void ResumeGame()
    {
        pausePanel.SetActive(false); // Ховаємо меню паузи
        Time.timeScale = 1f;         // ВАЖЛИВО: Запускаємо час назад!
    }

    // --------------------------------

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}