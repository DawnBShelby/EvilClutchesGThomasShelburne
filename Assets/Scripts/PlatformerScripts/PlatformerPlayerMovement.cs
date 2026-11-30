using UnityEngine;

public class PlatformerPlayerMovement : MonoBehaviour
{
    //Basic movement
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    private float moveDir;

    //Knockback
    public float knockbackForce = 10f;
    private bool gettingKnockback = false;

    //Jump Check
    private bool isGrounded = false;
    private bool onPlatform = false;
    public Transform groundCheck;
    public float groundCheckRadius = .2f;
    public LayerMask groundLayer;
    public LayerMask platformLayer;

    private Animator animator;
    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    private Vector3 spawnLocation;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        spawnLocation = transform.position;
    }

    
    void Update()
    {
        if (Input.GetKey(KeyCode.A)) moveDir = -1; //left

        if (Input.GetKey(KeyCode.D)) moveDir = 1; // right

        if (
            (!Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D)) || //pressing none
            (Input.GetKey(KeyCode.A) && Input.GetKey(KeyCode.D)) //pressing both
           ) moveDir = 0;

        if(!gettingKnockback) rb.linearVelocity = new Vector2(moveDir * moveSpeed, rb.linearVelocity.y);

        if (rb.linearVelocity.x < 0) sprite.flipX = true;


        else if (rb.linearVelocity.x > 0) sprite.flipX = false;

        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
        if(isGrounded || onPlatform) animator.SetBool("IsJumping", false);
        else animator.SetBool("IsJumping", true);

        if (Input.GetKeyDown(KeyCode.Space) && (isGrounded || onPlatform))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        if (transform.position.y < -7) transform.position = spawnLocation;

    }

    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        onPlatform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, platformLayer);

        Collider2D platform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, platformLayer);
        if (onPlatform) transform.SetParent(platform.transform);
        else transform.SetParent(null);

        if (isGrounded) gettingKnockback = false;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && (isGrounded || onPlatform))
        {
            gettingKnockback = true;
            if (collision.transform.position.x < transform.position.x)
            {
                rb.linearVelocity = new Vector2(knockbackForce, knockbackForce/2);
            }
            else
            {
                rb.linearVelocity = new Vector2(-knockbackForce, knockbackForce/2);
            }
        }
    }
}
