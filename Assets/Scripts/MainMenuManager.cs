using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement; // Обов'язково для перемикання сцен!
using TMPro;

public class MainMenuManager : MonoBehaviour
{
    [Header("UI Панелі")]
    public GameObject loadingPanel;
    public GameObject menuPanel;

    [Header("Елементи Завантаження")]
    public TextMeshProUGUI loadingText;
    public float loadingDuration = 3f; // Скільки секунд триватиме екран завантаження

    [Header("Налаштування Сцен")]
    public string gameSceneName = "SampleScene"; // УВАГА: Впиши сюди точну назву твоєї ігрової сцени!

    void Start()
    {
        loadingPanel.SetActive(true);
        menuPanel.SetActive(false);

        StartCoroutine(SimulateLoading());
    }

    IEnumerator SimulateLoading()
    {
        float elapsedTime = 0f;

        // Поки час іде, збільшуємо відсотки
        while (elapsedTime < loadingDuration)
        {
            elapsedTime += Time.deltaTime;

            // Рахуємо від 0 до 1
            float progress = Mathf.Clamp01(elapsedTime / loadingDuration);
            // Перетворюємо у відсотки (0 - 100)
            int percent = Mathf.RoundToInt(progress * 100f);

            if (loadingText != null)
            {
                loadingText.text = percent + " %";
            }

            yield return null; // Чекаємо наступного кадру
        }

        // Коли дійшло до 100% - ховаємо завантаження і показуємо меню
        loadingPanel.SetActive(false);
        menuPanel.SetActive(true);
    }

    // --- ФУНКЦІЇ ДЛЯ КНОПОК ---

    public void PlayGame()
    {
        // Ця команда завантажує твою основну сцену з грою
        SceneManager.LoadScene(gameSceneName);
    }

    public void QuitGame()
    {
        Debug.Log("Вихід з гри!"); // В редакторі гра не закриється, тому пишемо в консоль
        Application.Quit(); // А ця команда закриє гру на телефоні/ПК
    }
}