using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ShopInfo : MonoBehaviour
{
    public CanvasGroup infoCanvasGroup;
    public TMP_Text infoText;
    public TMP_Text description;
    public TMP_Text[] statsText;
    private RectTransform rectTransform;
    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }
    public void ShowInfo(ItemSO itemSO)
    {
        infoCanvasGroup.alpha = 1;
        infoText.text = itemSO.itemName;
        description.text = itemSO.itemDescription;
        List<string> stats = new List<string>();
        if (itemSO.currentHealth > 0) stats.Add("currentHealth:"+itemSO.currentHealth.ToString());
        if (itemSO.speed > 0) stats.Add("speed:"+itemSO.speed.ToString());
        if (itemSO.maxHealth > 0) stats.Add("maxHealth:"+itemSO.maxHealth.ToString());
        if (itemSO.duration > 0) stats.Add("duration:"+itemSO.duration.ToString());
        if (stats.Count <= 0)
            return;
        for (int i = 0; i < statsText.Length; i++)
        {
            if (i < stats.Count)
            {
                statsText[i].text = stats[i];
                statsText[i].gameObject.SetActive(true);
            }
            else
            {
                statsText[i].gameObject.SetActive(false);
            }
           
        }
      
    }
    public void HideInfo()
    {
        infoCanvasGroup.alpha = 0;
        infoText.text = "";
        description.text = "";
    }
    public void FollowMouse()
    {
        Vector3 mousePostion = Input.mousePosition;
        Vector3 offSet = new Vector3(10, -10, 0);
        rectTransform.position = mousePostion + offSet;
    }
}
