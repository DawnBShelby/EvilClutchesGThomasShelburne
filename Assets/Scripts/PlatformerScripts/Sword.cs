using UnityEngine;

public class Sword : MonoBehaviour
{
    //To prevent spam attacking
    [SerializeField] float timeBetweenAttack;
    public float startTimeBetweenAttack;
    public bool isAttacking = false;
    public float jumpForce = 5f;

    //Where the hitbox/sword animation plays depending on player rotation
    public Transform attackPositionRight;
    public Transform attackPositionLeft;
    public Transform attackPositionJump;
    public Transform currentPosition;

    public SpriteRenderer sprite;
    private Animator anim;
    private Rigidbody2D player;
    public BoxCollider2D hitBox;
    public GameObject slashSound;
    public GameObject stabSound;
    [SerializeField] bool isGrounded;
    [SerializeField] bool onPlatform;


    void Start()
    {
        anim = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
        player = GetComponentInParent<Rigidbody2D>();
        currentPosition = attackPositionRight.transform;
    }

    void Update()
    {
        if (GetComponentInParent<PlatformerPlayerMovement>().isGrounded == true) isGrounded = true;
        else isGrounded = false;
        if (GetComponentInParent<PlatformerPlayerMovement>().onPlatform == true) onPlatform = true;
        else onPlatform = false;
        if (isGrounded || onPlatform) anim.SetBool("IsGrounded", true);
        else anim.SetBool("IsGrounded", false);

        //Default animation has the sword sprite turned off in the animation, so it is invisible when not in use
        if (isAttacking) anim.SetBool("IsAttacking", true);
        else 
        {
            anim.Play("SwordStatic");
            anim.SetBool("IsAttacking", false);
        }

        //Makes is so that the direction that the player sprite is flipped determines where the animation and hitbox are
        if (GetComponentInParent<PlatformerPlayerMovement>().isFlipped == true && 
            (isGrounded || onPlatform))
        {
            transform.position = attackPositionLeft.position;
            currentPosition = attackPositionLeft.transform;
            sprite.flipX = true;
        }
        else if (GetComponentInParent<PlatformerPlayerMovement>().isFlipped == false && 
            (isGrounded || onPlatform))
        {
            transform.position = attackPositionRight.position;
            currentPosition = attackPositionRight.transform;
            sprite.flipX = false;
        }

        if (timeBetweenAttack <= 0)
        {
            //Normal attack
            if ((isGrounded || onPlatform) && Input.GetKeyDown(KeyCode.Mouse0))
            {
                isAttacking = true;
                hitBox.enabled = true;
                anim.Play("swordslash1");
                GameObject temp = Instantiate(slashSound, transform.position, Quaternion.identity);
                Destroy(temp, 1.0f);
                timeBetweenAttack = startTimeBetweenAttack;
            }

            //Makes it so that when the character is in the air they do a downstab instead of their normal attack
            else if (((isGrounded == false) && (onPlatform == false)) && Input.GetKeyDown(KeyCode.Mouse0))
            {
                isAttacking = true;
                hitBox.enabled = true;
                anim.Play("DownStab");
                transform.position = attackPositionJump.position;
                currentPosition = attackPositionJump.transform;
                GameObject temp = Instantiate(stabSound, transform.position, Quaternion.identity);
                Destroy(temp, 1.0f);
                timeBetweenAttack = startTimeBetweenAttack;
            }
        }
        else
        {
            timeBetweenAttack -= Time.deltaTime;
            hitBox.enabled = false;
        }
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        //Moved this bit from the foot collider to here, and made it so that the enemies only die if they are hit with the sword. Jumping on an enemy does not kill it.
        if (collision.gameObject.CompareTag("Ghost") || collision.gameObject.CompareTag("Slime"))
        {
            
            if (collision.GetComponent<EnemyPatrol>()) collision.GetComponent<EnemyPatrol>().GotHit();
            if (collision.GetComponent<Ghost>()) collision.GetComponent<Ghost>().GotHit();

            if (isAttacking && (!GetComponentInParent<PlatformerPlayerMovement>().isGrounded && !GetComponentInParent<PlatformerPlayerMovement>().onPlatform))
            {
                player.linearVelocity = new Vector2(player.linearVelocity.x, jumpForce);
            }
        }
    }

    private void OnDrawGizmosSelected() //This just makes it so that you can see the attack points in the scene manager
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(currentPosition.position, .5f);
    }


}
