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
        enemyMovement.ChangeState(EnemyState.KnockedBack);
        StartCoroutine(KnockdownCoroutine(knockbacktime, stuntime));
        Vector2 knockbackDirection = (transform.position - player.position).normalized;
        rb.linearVelocity = knockbackDirection * StatsManager.Instance.knockbackForce;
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
