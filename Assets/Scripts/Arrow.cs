using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

public class Arrow : MonoBehaviour
{
    public Rigidbody2D rb;
   public Vector2 direction = Vector2.right;
    public float arrowspeed = 2;
    public float arrowspawn = 2;
    public LayerMask enemylayer;
    public LayerMask obstacleLayer;
    public SpriteRenderer sr;
    public Sprite buriedArrow;
    public int damage;
    void Start()
    {
        rb.linearVelocity = direction * arrowspeed;
        RotateArrow();
        Destroy(gameObject, arrowspawn);
    }
    void RotateArrow()
    {
        float deg = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, deg));
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if ((enemylayer.value & (1 << collision.gameObject.layer)) > 0)
        {
            EnemyHealth health = collision.gameObject.GetComponent<EnemyHealth>();
            if (health != null)
            {
                health.ChangeHealth(-damage);
            }

            EnemyKnockDown knockDown = collision.gameObject.GetComponent<EnemyKnockDown>();
            if (knockDown != null)
            {
                // 用箭自己的飞行方向击退，而不是玩家到敌人的方向
                knockDown.KnockDownByDirection(direction, StatsManager.Instance.knockbackForce,
                                               StatsManager.Instance.knockbackTime,
                                               StatsManager.Instance.stuntime);
            }

            AttachToTraget(collision.gameObject.transform);
        }
        else if ((obstacleLayer.value & (1 << collision.gameObject.layer)) > 0)
        {
            AttachToTraget(collision.gameObject.transform);
        }
    }
    void AttachToTraget(Transform traget)
    {
        sr.sprite = buriedArrow;
        rb.linearVelocity = Vector2.zero;
        transform.SetParent(traget);
    }
}
