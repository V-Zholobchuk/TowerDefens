using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.UI; // --- НОВЕ: Підключаємо роботу з кнопками UI ---

[System.Serializable]
public class RandomWave
{
    [Header("Кого спавнимо")]
    public GameObject[] allowedEnemies;
    public int totalEnemiesToSpawn = 15;
    public int minClusterSize = 1;
    public int maxClusterSize = 4;
    public float delayBetweenClusters = 2f;
    public float delayInsideCluster = 0.3f;
}

// --- НОВИЙ КЛАС ДЛЯ ВІДКРИТТЯ ВЕЖ ---
[System.Serializable]
public class TowerUnlock
{
    public string towerName; // Просто назва для тебе, щоб не заплутатись в Інспекторі (напр. "Гармата")
    public Button shopButton; // Кнопка покупки цієї вежі в UI
    public int unlockAtRound; // На якому раунді вона стане доступною (напр. 3)
}

public class WaveSpawner : MonoBehaviour
{
    [Header("Налаштування хвиль")]
    public RandomWave[] waves;
    public Transform spawnPoint;

    [Header("Відкриття Веж")]
    public TowerUnlock[] towerUnlocks; // Список кнопок, які ми будемо блокувати/розблоковувати

    [Header("UI")]
    public GameObject startButton;
    public TextMeshProUGUI roundText;

    private int currentWaveIndex = 0;
    private bool isSpawning = false;
    private int enemiesAlive = 0;

    void Start()
    {
        UpdateRoundText();
        CheckTowerUnlocks();
        foreach (RandomWave wave in waves)
        {
            foreach (GameObject enemyPrefab in wave.allowedEnemies)
            {
                if (ObjectPooler.instance != null)
                {
                    ObjectPooler.instance.CreatePool(enemyPrefab, 20);
                }
            }
        }
}

    void Update()
    {
        enemiesAlive = GameObject.FindGameObjectsWithTag("Enemy").Length;
    }

    public void StartNextWave()
    {
        if (isSpawning || enemiesAlive > 0) return;

        if (currentWaveIndex < waves.Length)
        {
            startButton.SetActive(false);
            StartCoroutine(SpawnRandomWave());
        }
    }

    IEnumerator SpawnRandomWave()
    {
        isSpawning = true;
        RandomWave currentWave = waves[currentWaveIndex];
        int enemiesSpawnedSoFar = 0;

        while (enemiesSpawnedSoFar < currentWave.totalEnemiesToSpawn)
        {
            int clusterSize = Random.Range(currentWave.minClusterSize, currentWave.maxClusterSize + 1);

            if (enemiesSpawnedSoFar + clusterSize > currentWave.totalEnemiesToSpawn)
            {
                clusterSize = currentWave.totalEnemiesToSpawn - enemiesSpawnedSoFar;
            }

            for (int i = 0; i < clusterSize; i++)
            {
                int randomEnemyIndex = Random.Range(0, currentWave.allowedEnemies.Length);
                GameObject randomPrefab = currentWave.allowedEnemies[randomEnemyIndex];

                SpawnEnemy(randomPrefab);
                enemiesSpawnedSoFar++;

                yield return new WaitForSeconds(currentWave.delayInsideCluster);
            }
            yield return new WaitForSeconds(currentWave.delayBetweenClusters);
        }

        currentWaveIndex++;
        isSpawning = false;

        UpdateRoundText();
        CheckTowerUnlocks(); // --- НОВЕ: Після закінчення хвилі перевіряємо, чи не відкрилась нова вежа! ---

        StartCoroutine(WaitForWaveEnd());
    }

    IEnumerator WaitForWaveEnd()
    {
        // Чекаємо, поки всі вороги помруть
        while (enemiesAlive > 0)
        {
            yield return null;
        }

        if (currentWaveIndex < waves.Length)
        {
            // Якщо є ще хвилі - показуємо кнопку "Start Wave"
            startButton.SetActive(true);
        }
        else
        {
            // --- ОСЬ ТУТ ДОДАЄМО ЗАТРИМКУ ---
            Debug.Log("Всі хвилі пройдено! Чекаємо пару секунд...");

            // Гра почекає 2 секунди (можеш змінити на 1.5f або 3f, як тобі більше подобається)
            yield return new WaitForSeconds(2f);

            if (roundText != null) roundText.text = "Перемога!";

            if (GameUIManager.instance != null)
            {
                GameUIManager.instance.ShowVictory();
            }
            else
            {
                Debug.LogError("GameUIManager не знайдено на сцені!");
            }
        }
    }
    void SpawnEnemy(GameObject prefab)
    {
        if (prefab != null && spawnPoint != null)
        {
            ObjectPooler.instance.SpawnFromPool(prefab, spawnPoint.position, spawnPoint.rotation);
        }
    }

    void UpdateRoundText()
    {
        if (roundText != null)
        {
            int displayRound = currentWaveIndex + 1;
            if (displayRound > waves.Length) displayRound = waves.Length;
            roundText.text = " " + displayRound + " / " + waves.Length;
        }
    }

    // --- НОВА ФУНКЦІЯ: Логіка блокування кнопок ---
    void CheckTowerUnlocks()
    {
        int currentRound = currentWaveIndex + 1; // Раунд, який зараз почнеться (або йде)

        foreach (TowerUnlock unlock in towerUnlocks)
        {
            if (unlock.shopButton != null)
            {
                // Якщо поточний раунд більший або дорівнює потрібному - робимо кнопку клікабельною
                if (currentRound >= unlock.unlockAtRound)
                {
                    unlock.shopButton.interactable = true;
                }
                else
                {
                    unlock.shopButton.interactable = false; // Робимо сірою і неклікабельною
                }
            }
        }
    }
}