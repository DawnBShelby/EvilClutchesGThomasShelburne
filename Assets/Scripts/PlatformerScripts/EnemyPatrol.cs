using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    public Transform pointA;
    public Transform pointB;
    public float speed = 2f;
    private Transform currentPoint;
    private Animator animator;
    public GameObject deathSound;



    public bool takingDamage = false;
    public bool isDead = false;

    void Start()
    {

        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        currentPoint = pointA.transform;
        animator = GetComponent<Animator>();
 
    }


    void Update()
    {
        Vector2 point = currentPoint.position - transform.position;
        if (!takingDamage)
        {
            if(currentPoint == pointB) rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);
            else rb.linearVelocity = new Vector2(-speed, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }

        if (isDead) gameObject.SetActive(false);

        if (Mathf.Abs(transform.position.x - currentPoint.position.x) < 0.5f)
        {
            if (currentPoint == pointB) currentPoint = pointA;
            else currentPoint = pointB;
        }
        if (rb.linearVelocity.x < 0) sprite.flipX = true;
        else if (rb.linearVelocity.x > 0) sprite.flipX = false;


    }

    public void GotHit()
    {
        GameObject temp = Instantiate(deathSound, transform.position, Quaternion.identity);
        Destroy(temp, 1.0f);
        animator.Play("SlimeGreenDeath");
    }

}
