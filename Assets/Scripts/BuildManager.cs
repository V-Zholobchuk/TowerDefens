using UnityEngine;
using TMPro;
public class BuildManager : MonoBehaviour
{
    public static BuildManager instance;
    [Header("Префаби Веж")]
    public GameObject archerPrefab;
    public GameObject cannonPrefab;
    public GameObject magePrefab;
    public GameObject freezerPrefab;
    [Header("Економіка")]
    public int gold = 300;
    public TextMeshProUGUI goldText;
    void Awake()
    {
        instance = this;
    }
    void Start()
    {
        UpdateGoldUI();
    }
    public bool BuildArcher(Node node)
    {
        int cost = GetTowerCost(archerPrefab);
        if (gold < cost) return false;
        gold -= cost;
        UpdateGoldUI();
        GameObject tower = Instantiate(archerPrefab, node.transform.position, Quaternion.identity);
        node.tower = tower;
        node.gameObject.SetActive(false);
        return true;
    }
    public bool BuildCannon(Node node)
    {
        int cost = GetTowerCost(cannonPrefab);
        if (gold < cost) return false;
        gold -= cost;
        UpdateGoldUI();
        GameObject tower = Instantiate(cannonPrefab, node.transform.position, Quaternion.identity);
        node.tower = tower;
        node.gameObject.SetActive(false);
        return true;
    }
    public bool BuildMage(Node node)
    {
        int cost = GetTowerCost(magePrefab);
        if (gold < cost) return false;
        gold -= cost;
        UpdateGoldUI();
        GameObject tower = Instantiate(magePrefab, node.transform.position, Quaternion.identity);
        node.tower = tower;
        node.gameObject.SetActive(false);
        return true;
    }
    public bool BuildFreezer(Node node)
    {
        int cost = GetTowerCost(freezerPrefab);
        if (gold < cost) return false;
        gold -= cost;
        UpdateGoldUI();
        GameObject tower = Instantiate(freezerPrefab, node.transform.position, Quaternion.identity);
        node.tower = tower;
        node.gameObject.SetActive(false);
        return true;
    }
        private int GetTowerCost(GameObject prefab)
    {
        if (prefab == null) return 0;
        Tower t = prefab.GetComponent<Tower>();
        if (t != null && t.towerData != null) return t.towerData.cost;
        CannonTower c = prefab.GetComponent<CannonTower>();
        if (c != null && c.towerData != null) return c.towerData.cost;
        MageTower m = prefab.GetComponent<MageTower>();
        if (m != null && m.towerData != null) return m.towerData.cost;
        return 0;
    }
    public void UpdateGoldUI()
    {
        if (goldText != null) goldText.text = gold.ToString();
    }
}