using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    private Rigidbody2D rb;
    private SpriteRenderer sprite;
    public Transform pointA;
    public Transform pointB;
    public float speed = 2f;
    private Transform currentPoint;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        currentPoint = pointA.transform;
    }


    void Update()
    {
        Vector2 point = currentPoint.position - transform.position;
        if(currentPoint == pointB) rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);
        else rb.linearVelocity = new Vector2(-speed, rb.linearVelocity.y);

        if (Vector2.Distance(transform.position, currentPoint.position) < 0.5f)
        {
            if (currentPoint == pointB) currentPoint = pointA;
            else currentPoint = pointB;
        }
    }
}
