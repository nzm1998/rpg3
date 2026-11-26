using UnityEngine;

public class EnemyCombat : MonoBehaviour
{

public Transform attackPoint;

public LayerMask playerLayer;
public void Attack()
{
    Collider2D[] hitPlayers = Physics2D.OverlapCircleAll(attackPoint.position, StatsManager.Instance.weaponRange, playerLayer);
    foreach (Collider2D player in hitPlayers)
    {
        player.GetComponent<PlayerHealth>().ChangeHealth(-StatsManager.Instance.damage);
        player.GetComponent<PlayerMovement>().Knockback(transform, StatsManager.Instance.knockbackForce, StatsManager.Instance.stuntime);
    }
}
}