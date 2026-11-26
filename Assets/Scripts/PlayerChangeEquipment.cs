using UnityEngine;

public class PlayerChangeEquipment : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public PlayerBow bow;
    public PlayerCombat combat;
    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("changeEquipment"))
        {
            bow.enabled = !bow.enabled;
            combat.enabled = !combat.enabled;
        }
    }
}
