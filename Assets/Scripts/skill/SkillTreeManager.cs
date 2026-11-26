using UnityEngine;
using TMPro;

public class SkillTreeManager : MonoBehaviour
{
  public SkillSlot[] skillSlots;
  public TMP_Text skillPointsText;
  public int skillPoints;
  void OnEnable()
  {
    SkillSlot.OnSkillUpgraded += HandleSkillPoints;
    SkillSlot.OnSkillMaxed += HandleMaxedSkill;
    ExpManager.OnLevelUp += UpdateSkillPoints;
    
  }
    void OnDisable()
    {
        SkillSlot.OnSkillUpgraded -= HandleSkillPoints;
        SkillSlot.OnSkillMaxed -= HandleMaxedSkill;
        ExpManager.OnLevelUp -= UpdateSkillPoints;
    }
  void Start()
  {
    foreach (SkillSlot slot in skillSlots)
    {
      slot.skillButton.onClick.AddListener(() => CheckskillPoints(slot));
      UpdateSkillPoints(0); // Initialize skill points display
    }
  }
  public void CheckskillPoints(SkillSlot slot)
  {
    if (skillPoints > 0)
    {
      slot.TryUpgradeSkill();
    }
  }
  public void UpdateSkillPoints(int amount)
  {
    skillPoints += amount;
    skillPointsText.text = "Skill Points: " + skillPoints.ToString();
  }
  private void HandleSkillPoints(SkillSlot slot)
  {
    if (skillPoints>0)
    {
      UpdateSkillPoints(-1); // Deduct skill point when a skill is upgraded
    }
  }
  private void HandleMaxedSkill(SkillSlot slot)
  {
   foreach (SkillSlot s in skillSlots)
    {
        if(s.isUnlocked==false && s.CanUnLockSkill())
        {
       s.Unlock();
        }
    }

  }

}
