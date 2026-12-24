using UnityEngine;
using Unity.Cinemachine;
using System;

public class AttackingEnemy : MonoBehaviour //ONLY FOR BOSS
{
    [Header("Attack Settings")]
    public Transform attackOrigin;
    public float attackRadius = 1f;
    public int Damage = 15;
    public LayerMask playerLayer;
    public float attackCooldown = 1f;

    [Header("Movement Settings")]
    public float moveSpeed = 3f;
    public float detectionRange = 20f;
    public float attackRange = 3.5f;

    [Header("References")]
    public Animator animator;
    public Transform player;
    [SerializeField] private SpriteRenderer spriteRenderer;
    public CinemachineImpulseSource impulseSource;

    private Transform enemyTransform;
    private float lastAttackTime = -Mathf.Infinity;
    private bool isAttacking = false;
    public bool isCollidingWithPlayer=false;

    private void Start()
    {
        enemyTransform = transform;

        if (animator == null)
            animator = GetComponent<Animator>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (player == null) return;

        float distanceToPlayer = Vector2.Distance(enemyTransform.position, player.position);
        Flip();

        if (isAttacking)
            return;

        if (!isCollidingWithPlayer && distanceToPlayer <= detectionRange && distanceToPlayer > attackRange)
        {
            animator.SetBool("isMoving", true);
            animator.SetBool("idle", false);
            MoveTowardsPlayer();
        }
        else if (distanceToPlayer <= attackRange)
        {
            Debug.Log("Enemy Near Player");
            animator.SetBool("isMoving", false);
            animator.SetBool("idle", true);
            AttemptAttack();
        }
        else
        {
            animator.SetBool("isMoving", false);
            animator.SetBool("idle", true);
        }
    }

    private void MoveTowardsPlayer()
    {
        Vector2 direction = (player.position - enemyTransform.position).normalized;
        enemyTransform.position = Vector2.MoveTowards(enemyTransform.position, player.position, moveSpeed * Time.deltaTime);
    }

    private void Flip()
    {
        if (player == null) return;

        Vector3 scale = transform.localScale;
        if (player.position.x < transform.position.x)
            scale.x = Mathf.Abs(scale.x);
        else
            scale.x = -Mathf.Abs(scale.x);
        transform.localScale = scale;
    }

    private void AttemptAttack()
    {
        if (Time.time - lastAttackTime >= attackCooldown)
        {
            isAttacking = true;
            animator.SetTrigger("attack");
            animator.SetBool("isMoving", false);
            lastAttackTime = Time.time;
        }
    }

    public void DealDamage()
    {
        Collider2D[] hitPlayers = Physics2D.OverlapCircleAll(attackOrigin.position, attackRadius, playerLayer);
        foreach (Collider2D playerCollider in hitPlayers)
        {
            PlayerHealth playerHealth = playerCollider.GetComponentInParent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(Damage);


                if (impulseSource != null)
                {
                    impulseSource.GenerateImpulse();
                }
            }
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isCollidingWithPlayer = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isCollidingWithPlayer = false;
        }
    }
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