using UnityEngine;
using System.Collections.Generic;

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
    float facing = transform.localScale.x >= 0f ? 1f : -1f;
    HashSet<EnemyHealth> damaged = new HashSet<EnemyHealth>();
    foreach (Collider2D hit in hitEnemies)
    {
        EnemyHealth enemy = hit.GetComponentInParent<EnemyHealth>();
        if (enemy == null || damaged.Contains(enemy))
        {
            continue;
        }

        // 只打身前：怪物必须在角色朝向的一侧，身后打不到
        Vector2 toEnemy = (Vector2)enemy.transform.position - (Vector2)transform.position;
        if (toEnemy.x * facing < -0.05f)
        {
            continue;
        }

        damaged.Add(enemy);
        enemy.ChangeHealth(-StatsManager.Instance.damage);

        EnemyKnockDown knockDown = enemy.GetComponent<EnemyKnockDown>();
        if (knockDown != null)
        {
            knockDown.KnockDown(transform, StatsManager.Instance.knockbackForce, StatsManager.Instance.knockbackTime, StatsManager.Instance.stuntime);
        }
    }
}
public void StopAttack()
{
    anim.SetBool("isattacking", false);
}
}
