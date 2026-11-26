using UnityEngine;
using TMPro;
public class EnemyHealth : MonoBehaviour
{
public int expReward=3;
public delegate void OnEnemyDeath(int expReward);
public static event OnEnemyDeath OnEnemyDied;
public void ChangeHealth(int amount)
{
    StatsManager.Instance.currentHealth += amount;
   
    if (StatsManager.Instance.currentHealth <= 0)
    {
      gameObject.SetActive(false);
      OnEnemyDied?.Invoke(expReward);
    }
}
}
