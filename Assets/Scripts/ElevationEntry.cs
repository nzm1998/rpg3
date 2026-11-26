using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class ElevationEntry : MonoBehaviour
{
    public Collider2D[] mountainColliders;
    public Collider2D[] boundaryColliders;
 
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Player entered mountain area1");
        if (collision.gameObject.tag == "Player")
        {
            Debug.Log("Player entered mountain area");
            foreach (Collider2D mountainCollider in mountainColliders)
            {
                mountainCollider.enabled = false;
            }
            foreach (Collider2D boundaryCollider in boundaryColliders)
            {
                boundaryCollider.enabled = true;
            }
            collision.gameObject.GetComponent<SpriteRenderer>().sortingOrder = 15;
        }
    }
  

}
