using UnityEngine;

public class NpcPatrol: MonoBehaviour
{
    public Vector2[] patrolPoints;
    public Vector2 traget;
    public float speed = 2;

    private Rigidbody2D rb;
    private int index=0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        traget = patrolPoints[index];
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 direction = ((Vector3)traget - transform.position).normalized;
        if((direction.x>0&&transform.localScale.x<0)||(direction.x>0&&transform.localScale.x>0))
        {
            transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);
        }
        rb.linearVelocity = direction * speed;

        if (Vector2.Distance(traget, transform.position) <= 0.1f)
        {
            SetPoint();
        }
    }
    private void SetPoint()
    {
        index = (index + 1) % patrolPoints.Length;
        traget = patrolPoints[index];
    }
}
