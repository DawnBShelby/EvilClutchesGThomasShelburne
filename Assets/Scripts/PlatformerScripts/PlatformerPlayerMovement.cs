using System.Collections;
using UnityEngine;

public class PlatformerPlayerMovement : MonoBehaviour
{
    //Basic movement
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public float moveDir;

    //Jump Check
    public bool isGrounded = false;
    public bool onPlatform = false;
    public Transform groundCheck;
    public float groundCheckRadius = .2f;
    public LayerMask groundLayer;
    public LayerMask platformLayer;

    //Dash
    private bool canDash = true;
    private bool isDashing;
    [SerializeField] private float dashingPower = 24f;
    [SerializeField] private float dashingTime = 0.2f;
    [SerializeField] private float dashingCooldown = 1f;

    //Knockback
    public float knockbackForce = 10f;
    private bool gettingKnockback = false;


    //To be called upon in other scripts depending on if the sprite is flipped
    public bool isFlipped;

    //Sound effects
    public GameObject jumpSound;
    public GameObject dashSound;
    public GameObject knockbackSound;

    private Animator animator;
    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    [SerializeField] private TrailRenderer tr;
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

        if (isDashing) return;

        if (Input.GetKey(KeyCode.A)) moveDir = -1; //move left

        if (Input.GetKey(KeyCode.D)) moveDir = 1; //move right

        if (
            (!Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D)) || //prevents movement when pressing none
            (Input.GetKey(KeyCode.A) && Input.GetKey(KeyCode.D)) //prevents movement when pressing both
           ) moveDir = 0;

        if (!gettingKnockback) rb.linearVelocity = new Vector2(moveDir * moveSpeed, rb.linearVelocity.y);

        if (isFlipped) sprite.flipX = true;
        else sprite.flipX = false;

        if (rb.linearVelocity.x < 0) isFlipped = true;

        else if (rb.linearVelocity.x > 0) isFlipped = false;

        //Jumping
        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));
        if (isGrounded || onPlatform) animator.SetBool("IsJumping", false);
        else animator.SetBool("IsJumping", true);

        if (Input.GetKeyDown(KeyCode.Space) && (isGrounded || onPlatform))
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            GameObject temp = Instantiate(jumpSound, transform.position, Quaternion.identity);
            Destroy(temp, 1.0f);

        }

        //Dashing
        if (Input.GetKeyDown(KeyCode.LeftShift) && canDash)
        {
            StartCoroutine(Dash());
        }

        //Falling off of the map
        if (transform.position.y < -15) DeathScreen.instance.OpenEndScreen();

    }

    private void FixedUpdate()
    {
        if (isDashing) return;
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer); //sets the player to grounded if feet touching ground
        onPlatform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, platformLayer); //sets the player to on platform if feet touching platform

        Collider2D platform = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, platformLayer);
        if (onPlatform) transform.SetParent(platform.transform);
        else transform.SetParent(null);

        if (isGrounded) gettingKnockback = false;
    }

    private IEnumerator Dash()
    {
        //start dashing
        GameObject temp = Instantiate(dashSound, transform.position, Quaternion.identity);
        Destroy(temp, 1.0f);
        animator.SetBool("IsDashing", true);
        canDash = false;
        isDashing = true;
        float originalGravity = rb.gravityScale;
        rb.gravityScale = 0f;
        if (!isFlipped) rb.linearVelocity = new Vector2(transform.localScale.x * dashingPower, 0f);
        else rb.linearVelocity = new Vector2(transform.localScale.x * -dashingPower, 0f);
        tr.emitting = true;
        yield return new WaitForSeconds(dashingTime);

        //end dashing
        tr.emitting = false;
        rb.gravityScale = originalGravity;
        isDashing = false;
        animator.SetBool("IsDashing", false);

        //dash cooldown
        yield return new WaitForSeconds(dashingCooldown);
        canDash = true;
    }

    void OnTriggerEnter2D(Collider2D collision) //knockback
    {
        if (((collision.gameObject.CompareTag("Ghost")) || (collision.gameObject.CompareTag("Slime"))) && (GetComponentInChildren<Sword>().isAttacking == false))
        {
            gettingKnockback = true;
            GameObject temp = Instantiate(knockbackSound, transform.position, Quaternion.identity);
            Destroy(temp, 1.0f);
            if (collision.transform.position.x < transform.position.x)
            {
                rb.linearVelocity = new Vector2(knockbackForce, knockbackForce);
            }
            else
            {
                rb.linearVelocity = new Vector2(-knockbackForce, knockbackForce);
            }
        }
    }
}
