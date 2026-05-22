using UnityEngine;
using System.Collections; // ОБОВ'ЯЗКОВО для роботи корутин

public class Enemy : MonoBehaviour
{
    [Header("Характеристики")]
    public int maxHp = 10; // НОВЕ: Зберігаємо максимальне HP, щоб знати, до скількох відновлювати
    public int hp;
    public int goldReward = 20;

    [Header("Заморозка (Службові змінні)")]
    private float originalSpeed;
    private float freezeTimer = 0f;
    private SpriteRenderer spriteRenderer;
    private EnemyMovement movementScript;

    private Animator animator;
    private bool isDead = false;

    // Змінив Start на Awake, щоб компоненти шукалися ОДИН РАЗ при першому створенні об'єкта
    void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        animator = GetComponentInChildren<Animator>();
        movementScript = GetComponent<EnemyMovement>();

        if (movementScript != null)
        {
            originalSpeed = movementScript.speed;
        }
    }

    // --- НОВЕ: Ця функція викликається ЩОРАЗУ, коли ворога дістають з Пулу ---
    void OnEnable()
    {
        hp = maxHp; // Відновлюємо здоров'я до максимуму
        isDead = false; // Робимо його живим
        gameObject.tag = "Enemy"; // Повертаємо тег, щоб вежі його бачили
        freezeTimer = 0f; // Знімаємо заморозку

        if (spriteRenderer != null) spriteRenderer.color = Color.white; // Повертаємо нормальний колір

        if (movementScript != null)
        {
            movementScript.enabled = true; // Знову дозволяємо йому йти
            movementScript.speed = originalSpeed;
        }

        // Скидаємо аніматор, щоб він не завис у стані смерті
        if (animator != null)
        {
            animator.Rebind();
            animator.Update(0f);
        }
    }

    void Update()
    {
        if (isDead) return;

        if (freezeTimer > 0)
        {
            freezeTimer -= Time.deltaTime;

            if (freezeTimer <= 0 && movementScript != null)
            {
                movementScript.speed = originalSpeed;
                if (spriteRenderer != null) spriteRenderer.color = Color.white;
            }
        }
    }

    public void TakeDamage(int damageAmount)
    {
        if (isDead) return;

        hp -= damageAmount;

        if (hp <= 0)
        {
            Die();
        }
    }

    public void Freeze(float slowFactor, float duration)
    {
        if (isDead) return;

        if (movementScript != null) movementScript.speed = originalSpeed * slowFactor;
        freezeTimer = duration;
        if (spriteRenderer != null) spriteRenderer.color = Color.cyan;
    }

    void Die()
    {
        isDead = true;

        gameObject.tag = "Untagged"; // Вежі перестають у нього стріляти

        if (movementScript != null) movementScript.enabled = false; // Зупиняємо

        BuildManager manager = Object.FindAnyObjectByType<BuildManager>();
        if (manager != null)
        {
            manager.gold += goldReward;
            manager.UpdateGoldUI();
        }

        if (animator != null)
        {
            animator.SetTrigger("Die");
        }

        // --- НОВЕ: Замість Destroy запускаємо таймер повернення в Пул ---
        StartCoroutine(ReturnToPoolAfterDelay(1f));
    }

    // --- НОВЕ: Корутина, яка чекає 1 секунду і ховає об'єкт ---
    IEnumerator ReturnToPoolAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay); // Чекаємо поки програється анімація смерті

        if (ObjectPooler.instance != null)
        {
            ObjectPooler.instance.ReturnToPool(this.gameObject); // Відправляємо в "гараж"
        }
        else
        {
            gameObject.SetActive(false); // Запасний варіант, якщо пулу немає
        }
    }
}