using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.UI;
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
[System.Serializable]
public class TowerUnlock
{
    public string towerName;
    public Button shopButton;
    public int unlockAtRound;
}
public class WaveSpawner : MonoBehaviour
{
    [Header("Налаштування хвиль")]
    public RandomWave[] waves;
    public Transform spawnPoint;
    [Header("Відкриття Веж")]
    public TowerUnlock[] towerUnlocks;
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
        CheckTowerUnlocks();
        StartCoroutine(WaitForWaveEnd());
    }
    IEnumerator WaitForWaveEnd()
    {
        while (enemiesAlive > 0)
        {
            yield return null;
        }
        if (currentWaveIndex < waves.Length)
        {
            startButton.SetActive(true);
        }
        else
        {
            Debug.Log("Всі хвилі пройдено! Чекаємо пару секунд...");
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
    void CheckTowerUnlocks()
    {
        int currentRound = currentWaveIndex + 1;
        foreach (TowerUnlock unlock in towerUnlocks)
        {
            if (unlock.shopButton != null)
            {
                if (currentRound >= unlock.unlockAtRound)
                {
                    unlock.shopButton.interactable = true;
                }
                else
                {
                    unlock.shopButton.interactable = false;
                }
            }
        }
    }
}