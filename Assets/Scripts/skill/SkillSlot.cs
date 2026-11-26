using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
public class SkillSlot : MonoBehaviour
{
  public SkillSo skillSo;
  public Image skillIconImage;
  public int currentLevel;
  public bool isUnlocked;
  public TMP_Text levelText;
  public Button skillButton;
  public List<SkillSlot> dependentSkills; // List of skills that depend on this skill
  public static event System.Action<SkillSlot> OnSkillUpgraded;
  public static event System.Action<SkillSlot> OnSkillMaxed;
private void OnValidate()
  {
   if (skillSo != null&&levelText != null)
    {
        UpdateUI();
    }

  }
  private void UpdateUI()
    {
      skillIconImage.sprite = skillSo.skillIcon;
      if(isUnlocked)
      {
        skillButton.interactable = true;
        levelText.text = currentLevel.ToString() + "/" + skillSo.maxLevel.ToString();
        skillIconImage.color = Color.white;
      }
      else
      {
        skillButton.interactable = false;
        levelText.text = "Locked";
        skillIconImage.color = Color.gray;
      }
    }
   public void TryUpgradeSkill()
    {
      if (isUnlocked && currentLevel < skillSo.maxLevel)
      {
        currentLevel++;
        UpdateUI();
        OnSkillUpgraded?.Invoke(this);
        if (currentLevel >= skillSo.maxLevel)
        {
          OnSkillMaxed?.Invoke(this);
        }
      }
    }
    public  void Unlock()
  {
   isUnlocked = true;
   UpdateUI();
  }
  public bool CanUnLockSkill()
  {
    foreach(SkillSlot dependentSkill in dependentSkills)
    {
      if (dependentSkill.isUnlocked == false||dependentSkill.currentLevel<dependentSkill.skillSo.maxLevel)
      {
        return false; // Cannot lock this skill because a dependent skill is unlocked
      }
    }
    return true;
  }
}
