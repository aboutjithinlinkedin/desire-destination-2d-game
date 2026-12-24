using System.Collections;
using UnityEngine;
using Unity.Cinemachine;

public class PlayerAttackNormalEnemy : MonoBehaviour
{
    [Header("Attack Settings")]
    public Transform attackOrigin;
    public float attackRadius = 1f;
    public LayerMask enemies;
    public int attackDamage = 35;
    public float knockbackForce = 3f;
    public float attackCooldown = 0.5f;

    [Header("Camera Shake")]
    public CinemachineImpulseSource impulseSource;

    private Animator anim;
    private float cooldownTimer = 0f;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    [System.Obsolete]
    private void Update()
    {
        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;

        if (cooldownTimer <= 0f && Input.GetMouseButtonDown(0))
        {
            Attack();
            cooldownTimer = attackCooldown;
        }
    }

    [System.Obsolete]
    private void Attack()
    {
        anim.SetBool("attack", true);
        StartCoroutine(ResetAttackBool());

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackOrigin.position, attackRadius, enemies);

        foreach (Collider2D enemyCollider in hitEnemies)
        {
            // Damage
            HealthManager enemyHealth = enemyCollider.GetComponent<HealthManager>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(attackDamage);
            }

            // Camera Shake
            impulseSource?.GenerateImpulse();

            // Knockback
            Rigidbody2D enemyRb = enemyCollider.GetComponent<Rigidbody2D>();
            if (enemyRb != null && !enemyRb.isKinematic)
            {
                Vector2 knockbackDirection = (enemyCollider.transform.position - transform.position).normalized;
                enemyRb.velocity = Vector2.zero;
                enemyRb.AddForce(knockbackDirection * knockbackForce, ForceMode2D.Impulse);
            }
        }
    }

    private IEnumerator ResetAttackBool()
    {
        yield return new WaitForSeconds(0.3f);
        anim.SetBool("attack", false);
    }

    private void OnDrawGizmosSelected()
    {
        if (attackOrigin != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackOrigin.position, attackRadius);
        }
    }
}
