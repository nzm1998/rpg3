using UnityEngine;

public class EnemyCombat : MonoBehaviour
{

public Transform attackPoint;

public LayerMask playerLayer;
public void Attack()
{
    Collider2D[] hitPlayers = Physics2D.OverlapCircleAll(attackPoint.position, StatsManager.Instance.enemyAttackRange, playerLayer);
    foreach (Collider2D player in hitPlayers)
    {
        player.GetComponent<PlayerHealth>().ChangeHealth(-StatsManager.Instance.enemyDamage);
        player.GetComponent<PlayerMovement>().Knockback(transform, StatsManager.Instance.knockbackForce, StatsManager.Instance.stuntime);
    }
}
}