using System.Collections;
using UnityEngine;
using Unity.Cinemachine;

public class Player_BOssAttack : MonoBehaviour
{
    public Transform attackOrigin;
    public float attackRadius = 1f;
    public LayerMask boss;
    public int attackDamage = 20;
    public float knockbackForce = 3f;
    public float attackCooldown = 0.5f;

    public CinemachineImpulseSource impulseSource;

    private Animator anim;
    private float cooldownTimer = 0f;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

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

    private void Attack()
    {
        anim.SetBool("attack", true);
        StartCoroutine(ResetAttackBool());

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackOrigin.position, attackRadius, boss);

        foreach (Collider2D enemyCollider in hitEnemies)
        {
            BossHealthFirst enemyHealth = enemyCollider.GetComponent<BossHealthFirst>();
            if (enemyHealth != null)
            {
                enemyHealth.currentHealth -= attackDamage;

                if (impulseSource != null)
                    impulseSource.GenerateImpulse();
            }

            Rigidbody2D enemyRb = enemyCollider.GetComponent<Rigidbody2D>();
            if (enemyRb != null)
            {
                Vector2 knockbackDir = (enemyCollider.transform.position - transform.position).normalized;
                enemyRb.AddForce(knockbackDir * knockbackForce, ForceMode2D.Impulse);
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
