using UnityEngine;
using Unity.VisualScripting;
using static UnityEditor.Timeline.Actions.MenuPriority;
using TMPro;
using UnityEngine.InputSystem.Composites;
using UnityEngine.EventSystems;
using System.Globalization;
using Unity.Mathematics;

public class InventoryManager : MonoBehaviour
{
    public InventorySlot[] itemSlots;
    public int gold;
    public TMP_Text goldtext;
    public UseItem useItem;
    public GameObject lootPrefab;
    public Transform playerTransform;
  

    void OnEnable()
    {
        Loop.OnItemLooted += AddItem;
    }
    void Start()
    {
        foreach(var slot in itemSlots)
        {
            slot.UpdateUI();
        }
    }
    void OnDisable()
    {
        Loop.OnItemLooted -= AddItem;
    }
    public void AddItem(ItemSO itemSO, int number)
    {
        if (itemSO.isGold == true)
        {
            gold += number;
            goldtext.text = gold.ToString();
            return;
        }
        foreach (var slot1 in itemSlots)
        {
            if (slot1.itemSO == itemSO && slot1.number < itemSO.stackSize)
            {
                int available = itemSO.stackSize - slot1.number;
                int amoutToAdd = Mathf.Min(available, number);
                slot1.number += amoutToAdd;
                number -= amoutToAdd;
                slot1.UpdateUI();
                if (number <= 0)
                {
                    return;
                }
            }
        }

        foreach (var slot in itemSlots)
        {
            if (slot.itemSO == null)
            {
                int amoutToAdd = Mathf.Min(itemSO.stackSize, slot.number);
                slot.itemSO = itemSO;
                slot.number = number;
                slot.UpdateUI();
                return;
            }


        }
        if (number > 0)
        {
            DropLoot(itemSO, number);
        }
    }
    public void DropItem(InventorySlot slot)
    {
        DropLoot(slot.itemSO, 1);
        slot.number--;
        if (slot.number <= 0)
        {
            slot.itemSO = null;
        }
        slot.UpdateUI();
    }
    private void DropLoot(ItemSO itemSO,int number)
    {
        Loop loop = Instantiate(lootPrefab, playerTransform.position, Quaternion.identity).GetComponent<Loop>();
        loop.Initialize(itemSO,number);
    }
    public void UseItem(InventorySlot slot)
    {
        if(slot.itemSO!=null&& slot.number >= 0)
        {
            useItem.ApplyItemEffect(slot.itemSO);
            slot.number--;
            if (slot.number <= 0)
            {
                slot.itemSO = null;
            }
            slot.UpdateUI();
        }
    }


}
