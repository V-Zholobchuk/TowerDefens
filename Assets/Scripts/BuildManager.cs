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

    // --- ФУНКЦІЇ БУДІВНИЦТВА ---
    // Повертають true, якщо вежа успішно куплена, і false - якщо немає грошей

    public bool BuildArcher(Node node)
    {
        if (gold < 100) return false; // Немає грошей - відмовляємо

        gold -= 100;
        UpdateGoldUI();

        GameObject tower = Instantiate(archerPrefab, node.transform.position, Quaternion.identity);
        node.tower = tower;
        node.gameObject.SetActive(false);
        return true; // Успішна покупка!
    }

    public bool BuildCannon(Node node)
    {
        if (gold < 200) return false;

        gold -= 200;
        UpdateGoldUI();

        GameObject tower = Instantiate(cannonPrefab, node.transform.position, Quaternion.identity);
        node.tower = tower;
        node.gameObject.SetActive(false);
        return true;
    }

    public bool BuildMage(Node node)
    {
        if (gold < 150) return false;

        gold -= 150;
        UpdateGoldUI();

        GameObject tower = Instantiate(magePrefab, node.transform.position, Quaternion.identity);
        node.tower = tower;
        node.gameObject.SetActive(false);
        return true;
    }

    public bool BuildFreezer(Node node)
    {
        if (gold < 120) return false;

        gold -= 120;
        UpdateGoldUI();

        GameObject tower = Instantiate(freezerPrefab, node.transform.position, Quaternion.identity);
        node.tower = tower;
        node.gameObject.SetActive(false);
        return true;
    }

    public void UpdateGoldUI()
    {
        if (goldText != null) goldText.text = gold.ToString();
    }
}