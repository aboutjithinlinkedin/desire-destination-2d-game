using UnityEngine;
using Unity.Cinemachine;

public class AssistantAttacking : MonoBehaviour
{
    [Header("Attack Settings")]
    public Transform attackOrigin;
    public float attackRadius = 1f;
    public int Damage = 5;
    public LayerMask enemyLayer;
    public float attackCooldown = 1f;

    [Header("References")]
    public Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;
    public CinemachineImpulseSource impulseSource;

    private float lastAttackTime = -Mathf.Infinity;
    private bool isAttacking = false;

    private void Start()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        TryDetectAndAttackEnemies();
    }

    private void TryDetectAndAttackEnemies()
    {
        if (isAttacking || Time.time - lastAttackTime < attackCooldown)
            return;

        Collider2D[] enemiesInRange = Physics2D.OverlapCircleAll(attackOrigin.position, attackRadius, enemyLayer);

        if (enemiesInRange.Length > 0)
        {
            animator.SetTrigger("attack");
            isAttacking = true;
            lastAttackTime = Time.time;
        }
        else
        {
            animator.SetBool("idle", true);
        }
    }

    // Called by animation event
    public void DealDamage()
    {
        Collider2D[] enemiesHit = Physics2D.OverlapCircleAll(attackOrigin.position, attackRadius, enemyLayer);

        foreach (Collider2D enemy in enemiesHit)
        {
            HealthManager enemyHealth = enemy.GetComponentInParent<HealthManager>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(Damage);

                if (impulseSource != null)
                    impulseSource.GenerateImpulse();
            }
        }
    }

    // Called by animation event
    public void EndAttack()
    {
        isAttacking = false;
    }

    private void OnDrawGizmosSelected()
    {
        if (attackOrigin == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackOrigin.position, attackRadius);
    }
}
