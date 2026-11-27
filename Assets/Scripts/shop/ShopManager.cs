using System.Collections.Generic;
using UnityEngine;
using NUnit.Framework;
using TMPro;
using System;
using UnityEngine.InputSystem.Interactions;

public class ShopManager : MonoBehaviour
{
    [SerializeField] private List<ShopItems> shopItems;
    [SerializeField] private ShopSlot[] shopSlots;
    [SerializeField] private InventoryManager inventoryManager;
    public static event Action<ShopManager,bool> OnShopStateChanged;
    void Start()
    {
        PopulateShopItems();
        OnShopStateChanged?.Invoke(this, false);
    }
    public void SetShopState(bool isActive)
    {
        OnShopStateChanged?.Invoke(this, isActive);
    }
    public void PopulateShopItems()
    {
        for (int i = 0; i < shopItems.Count && i < shopSlots.Length; i++)
        {
            ShopItems shopItem = shopItems[i];
            shopSlots[i].Initialize(shopItem.itemSO, shopItem.price);
            shopSlots[i].gameObject.SetActive(true);
        }
        for (int i = shopItems.Count; i < shopSlots.Length; i++)
        {
            shopSlots[i].gameObject.SetActive(false);
        }
    }
    public void TryBuy(ItemSO itemSO, int price)
    {
        if (itemSO != null && inventoryManager.gold >= price)
        {
            if (HasSpaceForItem(itemSO))
            {
                inventoryManager.gold -= price;
                inventoryManager.goldtext.text = inventoryManager.gold.ToString();
                inventoryManager.AddItem(itemSO, 1);
            }
        }
    }
    private bool HasSpaceForItem(ItemSO itemSO)
    {
        foreach (var item in inventoryManager.itemSlots)
        {
            if (item.itemSO == itemSO && item.number < itemSO.stackSize)
            {
                return true;
            }
            else if (item.itemSO == null)
            {
                return true;
            }
        }
        return false;
    }
    public void SellItem(ItemSO itemSO)
    {
        if (itemSO == null)
            return;
            foreach (var item in shopSlots)
            {
            if (item.itemSO == itemSO)
            {
                inventoryManager.gold += item.price;
                inventoryManager.goldtext.text = inventoryManager.gold.ToString();
                return;
            }
            }
    }

}
[System.Serializable]
public class ShopItems
{
    public ItemSO itemSO;
    public int price;
}
