using UnityEngine;

public class PlatformerPlayerMovement : MonoBehaviour
{
    //Variables
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    private float moveDir;

    private Rigidbody2D rb;

    //groundcheck
    private bool isGrounded = false;
    public Transform groundCheck;
    public float groundCheckRadius = .2f;
    public LayerMask groundLayer;

    private Animator animator;
    private SpriteRenderer sprite;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
    }

    
    void Update()
    {
        if (Input.GetKey(KeyCode.A)) moveDir = -1; //left

        if (Input.GetKey(KeyCode.D)) moveDir = 1; // right

        if (
            (!Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D)) || //pressing none
            (Input.GetKey(KeyCode.A) && Input.GetKey(KeyCode.D)) //pressing both
           ) moveDir = 0;

        rb.linearVelocity = new Vector2(moveDir * moveSpeed, rb.linearVelocity.y);

        if (rb.linearVelocity.x < 0) sprite.flipX = true;
        else if (rb.linearVelocity.x > 0) sprite.flipX = false;

        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
        animator.SetBool("IsJumping", !isGrounded);

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

    }

    private void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

}
