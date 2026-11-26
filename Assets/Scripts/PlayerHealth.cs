using UnityEngine;
using TMPro;
public class PlayerHealth : MonoBehaviour
{
public TMP_Text healthText;
public Animator anim;
void Start() {
    healthText.text = "hp: " + StatsManager.Instance.currentHealth.ToString() + "/" + StatsManager.Instance.maxHealth.ToString();
}
public void ChangeHealth(int amount)
{
    StatsManager.Instance.currentHealth += amount;
    anim.Play("textupdate");
    healthText.text = "hp: " + StatsManager.Instance.currentHealth.ToString() + "/" + StatsManager.Instance.maxHealth.ToString();
    if (StatsManager.Instance.currentHealth <= 0)
    {
      gameObject.SetActive(false);
    }

    
}
}
