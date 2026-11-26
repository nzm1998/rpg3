using UnityEngine;
using TMPro;
public class EnemyHealth : MonoBehaviour
{
public int expReward=3;
public int maxHealth;
public int currentHealth;
public delegate void OnEnemyDeath(int expReward);
public static event OnEnemyDeath OnEnemyDied;
void Start()
{
    if (maxHealth <= 0)
    {
        maxHealth = StatsManager.Instance.enemyMaxHealth;
    }
    currentHealth = maxHealth;
}
public void ChangeHealth(int amount)
{
    currentHealth += amount;

    if (currentHealth <= 0)
    {
      gameObject.SetActive(false);
      OnEnemyDied?.Invoke(expReward);
    }
}
}
