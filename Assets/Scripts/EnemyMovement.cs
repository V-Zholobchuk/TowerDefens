using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("Анімації")]
    public string animPrefix = "Orc";

    public PathManager pathManager;
    public float speed = 3f;
    public int currentPointIndex = 0;

    [Header("Налаштування Руху (Натовп)")]
    public float pathWidth = 0.3f;
    private Vector3 pathOffset;

    [Header("Атака Бази")]
    public int baseDamage = 1;
    public float attackRate = 1.5f;
    private bool isAttacking = false;
    private float attackTimer = 0f;
    private Base playerBase;

    private Animator animator;

    // Змінив Start на Awake, щоб базові пошуки робилися лише 1 раз при створенні
    void Awake()
    {
        if (pathManager == null)
        {
            pathManager = Object.FindAnyObjectByType<PathManager>();
        }

        animator = GetComponentInChildren<Animator>();
    }

    // --- НОВЕ: Ця функція стирає "минуле життя" орка при кожному діставанні з гаража ---
    void OnEnable()
    {
        // 1. Повертаємо його на першу точку маршруту
        currentPointIndex = 0;

        // 2. Вимикаємо режим атаки
        isAttacking = false;
        attackTimer = 0f;

        // 3. Генеруємо НОВЕ зміщення для натовпу (щоб він не ходив весь час по одній лінії)
        float randomX = Random.Range(-pathWidth, pathWidth);
        float randomY = Random.Range(-pathWidth, pathWidth);
        pathOffset = new Vector3(randomX, randomY, 0f);
    }

    void Update()
    {
        if (isAttacking)
        {
            AttackBase();
            return;
        }

        if (pathManager == null || currentPointIndex >= pathManager.waypoints.Length) return;

        Vector3 targetPos = pathManager.waypoints[currentPointIndex].position + pathOffset;

        Vector3 direction = targetPos - transform.position;
        UpdateAnimation(direction);

        transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPos) < 0.1f)
        {
            currentPointIndex++;

            if (currentPointIndex >= pathManager.waypoints.Length)
            {
                StartAttackingBase();
            }
        }
    }

    void UpdateAnimation(Vector3 dir)
    {
        if (animator == null) return;

        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.y))
        {
            if (dir.x > 0) animator.Play(animPrefix + "_Walk_Right");
            else animator.Play(animPrefix + "_Walk_Left");
        }
        else
        {
            if (dir.y > 0) animator.Play(animPrefix + "_Walk_Up");
            else animator.Play(animPrefix + "_Walk_Down");
        }
    }

    void StartAttackingBase()
    {
        isAttacking = true;
        playerBase = Object.FindAnyObjectByType<Base>();
    }

    void AttackBase()
    {
        if (playerBase == null) return;

        attackTimer -= Time.deltaTime;

        if (attackTimer <= 0)
        {
            playerBase.TakeDamage(baseDamage);
            attackTimer = attackRate;

            if (animator != null)
            {
                animator.SetTrigger("Attack");
            }

            Debug.Log("Орк вдарив базу на " + baseDamage + " урону!");
        }
    }
}