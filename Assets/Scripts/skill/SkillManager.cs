using UnityEngine;
using Unity.VisualScripting.Antlr3.Runtime.Misc;

public class SkillManager : MonoBehaviour
{
 void OnEnable()
    {
    SkillSlot.OnSkillUpgraded += HandleSkillPointsSpent;
    }
     void OnDisable()
    {
    SkillSlot.OnSkillUpgraded-= HandleSkillPointsSpent;
    }
    public void HandleSkillPointsSpent(SkillSlot slot)
    {
        string skillName = slot.skillSo.skillName;
        switch (skillName)
        {
            case "MaxHealthBoost":
                StatsManager.Instance.UpdateHealth(1);
                break;
            default :
                Debug.Log("zhaobudao" + skillName);
                break;
        }
    }
}
