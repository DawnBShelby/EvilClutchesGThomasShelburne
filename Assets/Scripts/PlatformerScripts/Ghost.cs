using UnityEngine;

public class Ghost : MonoBehaviour
{
    //New enemy, movement works the same as the moving platforms to allow it to move on the y axis.
    
    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    public Vector2 pos1;
    public Vector2 pos2;

    private Vector3 pos1_vec, pos2_vec;

    public Vector3 currentPosition;
    public float speed = 2f;
    private Animator animator;
    public GameObject deathSound;

    public bool takingDamage = false;
    public bool isDead = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        pos1_vec = new Vector3(pos1.x, pos1.y, 0);
        pos2_vec = new Vector3(pos2.x, pos2.y, 0);
        currentPosition = pos1_vec;
        animator = GetComponent<Animator>();
    }


    void Update()
    {
        if (!takingDamage)
        {
            transform.position = Vector2.MoveTowards(transform.position, currentPosition, speed * Time.deltaTime);
            if (Vector3.Distance(transform.position, currentPosition) < .5f)
            {
                if (currentPosition == pos1_vec) currentPosition = pos2_vec;
                else currentPosition = pos1_vec;
            }
            if (rb.linearVelocity.x < 0) sprite.flipX = false;
            else if (rb.linearVelocity.x > 0) sprite.flipX = true;
        }
        else
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }

        if (isDead) gameObject.SetActive(false);

    }

    public void GotHit()
    {
        GameObject temp = Instantiate(deathSound, transform.position, Quaternion.identity);
        Destroy(temp, 1.0f);
        animator.Play("GhostDeath");
    }

}
