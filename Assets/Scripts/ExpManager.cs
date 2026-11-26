using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
public class ExpManager : MonoBehaviour
{
int level=1;
int currentExp=0;
private int expToNextLevel=10;
float expMultiplier = 1.5f;
public static event Action<int> OnLevelUp;
    public Slider expSlider;
    public TMP_Text levelText;
    void OnEnable()
    {
        EnemyHealth.OnEnemyDied += GainExp;
    }
    void Start()
    {
        UpdateUI();
    }
    void OnDisable()
    {
        EnemyHealth.OnEnemyDied -= GainExp;
    }
    public void GainExp(int amount)
    {
        currentExp += amount;
        if (currentExp >= expToNextLevel)
        {
            LevelUp();
        }
        UpdateUI();
    }
    private void LevelUp()
    {
        level++;
        currentExp -= expToNextLevel;
        expToNextLevel = Mathf.RoundToInt(expToNextLevel * expMultiplier);
        OnLevelUp?.Invoke(1);
}
  public void UpdateUI()
    {
        expSlider.maxValue = expToNextLevel;
        expSlider.value = currentExp;
        levelText.text = "Level: " + level.ToString();
    }

}
