using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
public class StatsManager : MonoBehaviour
{
    public static StatsManager Instance;
    public StatsUI statsUI;
public TMP_Text healthText;
[Header("combat stats")]
public int damage;
public float knockbackForce;
public float attackcooldown;
public float weaponRange;
public float knockbackTime;
public float stuntime;
public float attackRange;
[Header("movement stats")]
  public float speed;
  [Header("health stats")]
    public int maxHealth;
    public int currentHealth;
[Header("enemy stats")]
  public int enemyDamage = 1;
  public float enemyAttackRange = 0.7f;
  public float enemyMoveSpeed = 2.6f;
  public float enemyAttackDistance = 1f;
  public float enemyAttackCooldown = 1.4f;
  public int enemyMaxHealth = 3;
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void UpdateHealth(int amount)
    {
        maxHealth += amount;
        healthText.text = "HP" + currentHealth + "/" + maxHealth;
    }

    public void UpdateCurrentHealth(int amount)
    {
        currentHealth += amount;
        if (currentHealth >= maxHealth)
        {
            currentHealth = maxHealth;
        }
        healthText.text = "HP" + currentHealth + "/" + maxHealth;
    }
       public void UpdateSpeed(float amount)
    {
        speed+= amount;
        statsUI.UpdateAll();
    }
}
