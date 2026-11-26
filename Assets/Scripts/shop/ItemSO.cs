using UnityEngine;
[CreateAssetMenu(fileName ="itemSO",menuName ="itemSO")]
public class ItemSO : ScriptableObject
{
    public string itemName;
   [TextArea] public string itemDescription;
    public Sprite itemSprite;
    public bool isGold;
    [Header("Stats")]
    public int damage;
    public int currentHealth;
    public float speed;
    public int maxHealth;
    [Header("For temp")]
    public float duration;
    public int stackSize = 3;



}
