using UnityEngine;
using TMPro;
public class Base : MonoBehaviour
{
    [Header("Характеристики")]
    public int hp = 20;
    private int maxHp;
    [Header("Інтерфейс")]
    public TextMeshProUGUI hpText;
    [Header("Спрайти станів")]
    public Sprite fullCastleSprite;
    public Sprite damagedCastleSprite;
    public Sprite destroyedCastleSprite;
    private SpriteRenderer spriteRenderer;
    void Start()
    {
        maxHp = hp;
        spriteRenderer = GetComponent<SpriteRenderer>();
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
        UpdateVisualState();
        if (hp <= 0)
        {
            hp = 0;
            UpdateHpUI();
            Debug.Log("ГРА ПРОГРАНА! База знищена.");
            WaveSpawner spawner = Object.FindAnyObjectByType<WaveSpawner>();
            if (spawner != null)
            {
                spawner.startButton.SetActive(false);
                spawner.enabled = false;
            }
            BuildManager builder = Object.FindAnyObjectByType<BuildManager>();
            if (builder != null)
            {
                builder.enabled = false;
            }
            Time.timeScale = 0f;
            GameUIManager.instance.ShowDefeat();
        }
        else
        {
            UpdateHpUI();
        }
    }
    void UpdateVisualState()
    {
        if (spriteRenderer == null) return;
        float hpPercent = (float)hp / maxHp * 100f;
        if (hp <= 0)
        {
            spriteRenderer.sprite = destroyedCastleSprite;
        }
        else if (hpPercent <= 50f)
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