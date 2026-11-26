using UnityEngine;
using TMPro;
public class StatsUI : MonoBehaviour
{
public GameObject[] statsSlots;
public CanvasGroup canvasGroup;
void Start() {
    UpdateAll();
}
void Update()
{
    if(Input.GetKeyDown(KeyCode.Tab))
    {
        UpdateAll();
        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        Time.timeScale = 0f;
    }
    else if(Input.GetKeyUp(KeyCode.Tab))
    {
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        Time.timeScale = 1f;
    }
}
public void UpdateDamage()
{
    statsSlots[0].GetComponentInChildren<TMP_Text>().text = "Damage: " + StatsManager.Instance.damage.ToString();
}
public void UpdateSpeed()
{
    statsSlots[1].GetComponentInChildren<TMP_Text>().text = "Speed: " + StatsManager.Instance.speed.ToString();
}
public void UpdateAll()
{
    UpdateDamage();
    UpdateSpeed();
}
}
