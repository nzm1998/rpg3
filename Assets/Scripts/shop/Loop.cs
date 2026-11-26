using System;
using Unity.VisualScripting;
using UnityEngine;

public class Loop : MonoBehaviour
{
    public ItemSO itemSO;
    public SpriteRenderer sr;
    public Animator anim;
    public int number;
    public static event Action<ItemSO, int> OnItemLooted;
    public bool canPickUp=true;
    public void OnValidate()
    {
        if (itemSO == null)
        {
            return;
        }
        else
        {
            UpdateAppearence();
        }
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player" && canPickUp == true)
        {
            anim.Play("loopitem");
            OnItemLooted?.Invoke(itemSO, number);
            Destroy(gameObject, .5f);
        }
    }
    void OnTriggerExit2D(Collider2D collision)
    {
         if (collision.gameObject.tag == "Player" )
        {
            canPickUp = true;
        }
    }
    public void Initialize(ItemSO itemSO, int number)
    {
        canPickUp = false;
        this.itemSO = itemSO;
        this.number = number;
        UpdateAppearence();
    }
    private void UpdateAppearence()
    {
          sr.sprite = itemSO.itemSprite;
            this.name = itemSO.itemName; 
    }
}
