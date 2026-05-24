using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
public class MainMenuManager : MonoBehaviour
{
    [Header("UI Панелі")]
    public GameObject loadingPanel;
    public GameObject menuPanel;
    [Header("Елементи Завантаження")]
    public TextMeshProUGUI loadingText;
    public float loadingDuration = 3f;
    [Header("Налаштування Сцен")]
    public string gameSceneName = "SampleScene";
    void Start()
    {
        loadingPanel.SetActive(true);
        menuPanel.SetActive(false);
        StartCoroutine(SimulateLoading());
    }
    IEnumerator SimulateLoading()
    {
        float elapsedTime = 0f;
        while (elapsedTime < loadingDuration)
        {
            elapsedTime += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsedTime / loadingDuration);
            int percent = Mathf.RoundToInt(progress * 100f);
            if (loadingText != null)
            {
                loadingText.text = percent + " %";
            }
            yield return null;
        }
        loadingPanel.SetActive(false);
        menuPanel.SetActive(true);
    }
    public void PlayGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }
    public void QuitGame()
    {
        Debug.Log("Вихід з гри!");
        Application.Quit();
    }
}