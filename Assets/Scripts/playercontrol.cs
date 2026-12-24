using Unity.Cinemachine;
using UnityEngine;

public class playercontrol : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed;
    public float Move;
    public float jump;

    [SerializeField] private SpriteRenderer sprite;
    private float traval;
    private Animator anim;
    public Vector2 boxSize;
    public float castDistance;
    public LayerMask groundLayer;
    public GameObject DamageZone;
    public ParticleSystem dust;
    public bool touch = false;
    public int assistantCount =0;
    public GameObject player;


    public Transform spawnPoint;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        int isNewGame = PlayerPrefs.GetInt("IsNewGame", 1); // 1 = new game by default

        if (isNewGame == 0)
        {
            float x = PlayerPrefs.GetFloat("LoadX", 0);
            float y = PlayerPrefs.GetFloat("LoadY", 0);
            transform.position = new Vector2(x, y);
        }
        else
        {
            if (spawnPoint != null)
                transform.position = spawnPoint.position;
            else
                transform.position = new Vector2(0f, -3.5f); // fallback spawn position
        }
    }

    void Update()
    {
        Move = Input.GetAxis("Horizontal");

        rb.linearVelocity = new Vector2(speed * Move, rb.linearVelocity.y);

        if (Input.GetButtonDown("Jump") && isGrounded())
        {
            rb.AddForce(new Vector2(rb.linearVelocity.x, (jump + 9) * 10));
            dust.Play();
        }

        anim.SetBool("run", Move != 0);
        anim.SetBool("isjumping", !isGrounded());

        Flip();
    }

    private bool isGrounded()
    {
        return Physics2D.BoxCast(transform.position, boxSize, 0, -transform.up, castDistance, groundLayer);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position - transform.up * castDistance, boxSize);
    }

    private void Flip()
    {
        if (Move > 0)
        {
            sprite.flipX = false;
            DamageZone.transform.localPosition = new Vector2(1.1f, DamageZone.transform.localPosition.y);
        }
        else if (Move < 0)
        {
            sprite.flipX = true;
            DamageZone.transform.localPosition = new Vector2(-1.1f, DamageZone.transform.localPosition.y);
        }

        traval = transform.position.x;

        if (isGrounded())
            dust.Play();
    }

    public bool canAttack()
    {
        return Move == 0 && isGrounded();
    }
}
