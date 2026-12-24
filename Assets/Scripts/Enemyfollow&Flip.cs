using UnityEngine;

public class enemyfollow : MonoBehaviour
{
    public float moveSpeed = 3f;
    public Transform player;
    public float detectionRange = 10f;

    private Transform enemyTransform;
    private bool IsMoving = false;
    private bool idle=true;
    private bool isFollowing = false;
    private bool isCollidingWithPlayer = false;

    [SerializeField] private SpriteRenderer spriteRenderer;

    private void Start()
    {
        enemyTransform = transform;

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
    }

    private void Update()
    {
        if (player == null) return;

        float distanceToPlayer = Vector2.Distance(enemyTransform.position, player.position);

        // Don't follow if colliding
        if (!isCollidingWithPlayer && distanceToPlayer <= detectionRange)
        {
            IsMoving = true;
            isFollowing = true;
            MoveTowardsPlayer();
        }
        else
        {
            isFollowing = false;
            idle = true;
        }
    }

    private void MoveTowardsPlayer()
    {
        if (!isFollowing) return;

        Vector2 direction = (player.position - enemyTransform.position).normalized;
        enemyTransform.position = Vector2.MoveTowards(enemyTransform.position, player.position, moveSpeed * Time.deltaTime);
        Flip(direction.x);
    }

    private void Flip(float directionX)
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = directionX > 0;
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
}