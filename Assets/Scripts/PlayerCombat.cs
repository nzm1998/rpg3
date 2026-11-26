using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
public Animator anim;
private float attackcooldownTimer = 0f;
public Transform attackPoint;
public LayerMask enemyLayer;
void Update()
{
        if (attackcooldownTimer > 0)
        {
            attackcooldownTimer -= Time.deltaTime;
        }
        if (Input.GetButtonDown("slash")){
            Attack();
        }   
}
public void Attack()
{
    if (attackcooldownTimer <= 0)
    {
        anim.SetBool("isattacking", true);
        attackcooldownTimer = StatsManager.Instance.attackcooldown;
    }
}
public void dealDamage()
{
    Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, StatsManager.Instance.weaponRange, enemyLayer);
    foreach (Collider2D enemy in hitEnemies)
    {
        enemy.GetComponent<EnemyHealth>().ChangeHealth(-StatsManager.Instance.damage);
        enemy.GetComponent<EnemyKnockDown>().KnockDown(transform, StatsManager.Instance.knockbackForce, StatsManager.Instance.knockbackTime, StatsManager.Instance.stuntime);
    }
}
public void StopAttack()
{
    anim.SetBool("isattacking", false);
}
}
