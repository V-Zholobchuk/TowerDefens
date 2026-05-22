using UnityEngine;
using TMPro; // Підключаємо роботу з текстом

public class Base : MonoBehaviour
{
    [Header("Характеристики")]
    public int hp = 20;
    private int maxHp; // Сюди ми збережемо стартове здоров'я для розрахунку 50%

    [Header("Інтерфейс")]
    public TextMeshProUGUI hpText; // Посилання на текст HP

    [Header("Спрайти станів")]
    public Sprite fullCastleSprite;      // Картинка цілої бази
    public Sprite damagedCastleSprite;   // Картинка розбитої бази (<= 50%)
    public Sprite destroyedCastleSprite; // Картинка знищеної бази (0)

    private SpriteRenderer spriteRenderer;

    void Start()
    {
        maxHp = hp; // Запам'ятовуємо, що максимум це 20
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Одразу ставимо картинку цілої бази
        if (spriteRenderer != null && fullCastleSprite != null)
        {
            spriteRenderer.sprite = fullCastleSprite;
        }

        UpdateHpUI();
    }

    public void TakeDamage(int damage)
    {
        if (hp <= 0) return;

        hp -= damage;

        // --- НОВИЙ КОД: Оновлюємо картинку ---
        UpdateVisualState();

        if (hp <= 0)
        {
            hp = 0;
            UpdateHpUI();
            Debug.Log("ГРА ПРОГРАНА! База знищена.");

            // Вимикаємо генератор хвиль
            WaveSpawner spawner = Object.FindAnyObjectByType<WaveSpawner>();
            if (spawner != null)
            {
                spawner.startButton.SetActive(false);
                spawner.enabled = false;
            }

            // Вимикаємо будівельника
            BuildManager builder = Object.FindAnyObjectByType<BuildManager>();
            if (builder != null)
            {
                builder.enabled = false; // Більше ніяких кліків та будівництва
            }

            Time.timeScale = 0f; // Зупиняємо час
            GameUIManager.instance.ShowDefeat();
        }
       
        else
        {
            UpdateHpUI();
        }
    }

    // Функція, яка перевіряє відсотки і міняє картинку
    void UpdateVisualState()
    {
        if (spriteRenderer == null) return;

        // Рахуємо відсоток здоров'я
        float hpPercent = (float)hp / maxHp * 100f;

        if (hp <= 0)
        {
            spriteRenderer.sprite = destroyedCastleSprite;
        }
        else if (hpPercent <= 50f) // Якщо 50% або менше
        {
            spriteRenderer.sprite = damagedCastleSprite;
        }
        else
        {
            spriteRenderer.sprite = fullCastleSprite;
        }
    }

    void UpdateHpUI()
    {
        if (hpText != null)
        {
            hpText.text = "" + hp;
        }
    }
}