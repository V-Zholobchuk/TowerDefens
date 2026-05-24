using UnityEngine;
using System.Collections;
public class Enemy : MonoBehaviour
{
    [Header("Характеристики")]
    public int maxHp = 10;
    public int hp;
    public int goldReward = 20;
    [Header("Заморозка (Службові змінні)")]
    private float originalSpeed;
    private float freezeTimer = 0f;
    private SpriteRenderer spriteRenderer;
    private EnemyMovement movementScript;
    private Animator animator;
    private bool isDead = false;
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
    void OnEnable()
    {
        hp = maxHp;
        isDead = false;
        gameObject.tag = "Enemy";
        freezeTimer = 0f;
        if (spriteRenderer != null) spriteRenderer.color = Color.white;
        if (movementScript != null)
        {
            movementScript.enabled = true;
            movementScript.speed = originalSpeed;
        }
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
        gameObject.tag = "Untagged";
        if (movementScript != null) movementScript.enabled = false;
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
        StartCoroutine(ReturnToPoolAfterDelay(1f));
    }
    IEnumerator ReturnToPoolAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (ObjectPooler.instance != null)
        {
            ObjectPooler.instance.ReturnToPool(this.gameObject);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}