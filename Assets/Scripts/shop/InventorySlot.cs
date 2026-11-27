using TMPro;
using UnityEngine.XR;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour,IPointerClickHandler
{
    public ItemSO itemSO;
    public Image image;
    public int number;
    public TMP_Text itemText;
    private InventoryManager inventoryManager;
    private static ShopManager activeShop;
    void Start()
    {
        inventoryManager = GetComponentInParent<InventoryManager>();
    }
    void OnEnable()
    {
        ShopManager.OnShopStateChanged += HandleShopStateChanged;
    }
    void OnDisable()
    {
        ShopManager.OnShopStateChanged -= HandleShopStateChanged;
    }
   public void HandleShopStateChanged(ShopManager shopManager , bool isactive)
    {
        activeShop = isactive ? shopManager : null;

    }
   public void OnPointerClick(PointerEventData eventData)
    {
        if (number > 0)
        {

            if (eventData.button == PointerEventData.InputButton.Left)
            {
                if (activeShop != null)
                {
                    activeShop.SellItem(itemSO);
                    number--;
                    UpdateUI();
                }
                else
                {
                if (itemSO.currentHealth > 0 &&
                    StatsManager.Instance.currentHealth >= StatsManager.Instance.maxHealth)
                {
                    return;
                }
                inventoryManager.UseItem(this);
                }
             
            }
            else if (eventData.button == PointerEventData.InputButton.Right)
            {
                inventoryManager.DropItem(this);
            }
        }
    }

    public void UpdateUI()
    {
        if (number <= 0)
            itemSO = null;
        if (itemSO != null)
        {
            image.sprite = itemSO.itemSprite;
            image.gameObject.SetActive(true);
            itemText.text = number.ToString();
        }
        else
        {
            image.gameObject.SetActive(false);
            itemText.text = "";
        }

    }
}
