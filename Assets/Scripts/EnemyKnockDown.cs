using UnityEngine;
using System.Collections;
public class EnemyKnockDown : MonoBehaviour
{

public Rigidbody2D rb;
private EnemyMovement enemyMovement;

void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        enemyMovement = GetComponent<EnemyMovement>();
    }

public void KnockDown(Transform player, float knockbackForce, float knockbacktime,float stuntime)
    {
        Vector2 knockbackDirection = ((Vector2)transform.position - (Vector2)player.position).normalized;
        KnockDownByDirection(knockbackDirection, knockbackForce, knockbacktime, stuntime);
    }

// 箭矢命中：按箭的飞行方向把人顶开
public void KnockDownByDirection(Vector2 direction, float knockbackForce, float knockbacktime, float stuntime)
    {
        if (direction.sqrMagnitude < 0.0001f)
        {
            direction = Vector2.right;
        }

        enemyMovement.ChangeState(EnemyState.KnockedBack);
        StartCoroutine(KnockdownCoroutine(knockbacktime, stuntime));
        rb.linearVelocity = direction.normalized * StatsManager.Instance.knockbackForce;
        Debug.Log("Knockback applied to enemy");
    }
    IEnumerator KnockdownCoroutine(float knockbackTime, float stuntime)
    {
        yield return new WaitForSeconds(knockbackTime);
        rb.linearVelocity = Vector2.zero;
        yield return new WaitForSeconds(stuntime);
        enemyMovement.ChangeState(EnemyState.Idle);
    }

}
