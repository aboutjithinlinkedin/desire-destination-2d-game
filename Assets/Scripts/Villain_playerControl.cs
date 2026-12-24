using UnityEngine;

public class Villain_playerControl : MonoBehaviour
{



    [SerializeField] private SpriteRenderer sprite;
    private Animator anim;
    public Vector2 boxSize;
    public float castDistance;
    public LayerMask groundLayer;
    public GameObject DamageZone;
    public float detectionRange = 10f;
    private Transform enemyTransform;
    public Transform player;


    public ParticleSystem dust;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();

    }

    // Update is called once per frame
    void Update()
    {
        float distanceToPlayer = Vector2.Distance(enemyTransform.position, player.position);


        if (distanceToPlayer <= 11)
        {
            anim.SetBool("run", true);
        }
        else
        {
            anim.SetBool("run", false);
        }
        anim.SetBool("isjumping", !isGrounded());
        if(distanceToPlayer==0)
        {

        }

    }
    private bool isGrounded()
    {
        if (Physics2D.BoxCast(transform.position, boxSize, 0, -transform.up, castDistance, groundLayer))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position - transform.up * castDistance, boxSize);
    }

    // filp function
   /* private void Flip()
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
       

    }
   // public bool canAttack()
    //{
       // return Move == 0 && isGrounded();
    /*/
}
