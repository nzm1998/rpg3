using UnityEngine;
[CreateAssetMenu(fileName = "New Skill", menuName = "Skill")]
public class SkillSo : ScriptableObject
{
  public string skillName;
  public int maxLevel;
  public Sprite skillIcon;
}
