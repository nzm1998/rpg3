
using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShopSlot : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler,IPointerMoveHandler
{
    public ItemSO itemSO;
    public TMP_Text itemName;
    public TMP_Text priceText;
    public Image itemImage;
    public int price;
    [SerializeField] private ShopManager shopManager;
    [SerializeField] private ShopInfo shopInfo;


    public void Initialize(ItemSO comeItemSO, int price)
    {
        itemSO = comeItemSO;
        itemImage.sprite = comeItemSO.itemSprite;
        itemName.text = comeItemSO.itemName;
        this.price = price;
        priceText.text = price.ToString();
    }
    public void OnBuyButtonClicked()
    {
        shopManager.TryBuy(itemSO,price);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        shopInfo.ShowInfo(itemSO);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
       shopInfo.HideInfo();
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        if(itemSO!=null)
        shopInfo.FollowMouse();
    }
}
