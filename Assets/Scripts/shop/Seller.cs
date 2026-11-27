using UnityEngine;
using Unity.VisualScripting;
using NUnit.Framework;

public class Seller : MonoBehaviour
{
    public Animator anim;
    public bool isIn = false;
    private bool isShopOpen = false;
    public CanvasGroup shopCanvasGroup;
    [SerializeField]private Camera camera;
    [SerializeField]private Vector3 offset=new Vector3(0,0,-1);
    private ShopManager shopManager;
    void Start()
    {
        shopManager = FindFirstObjectByType<ShopManager>();
    }
    void Update()
    {
        if (isIn)
        {
            if (Input.GetButtonDown("shop"))
            {
                if (!isShopOpen)
                {
                    shopCanvasGroup.alpha = 1;
                    isShopOpen = true;
                    shopManager?.SetShopState(true);
                    shopCanvasGroup.interactable = true;
                    shopCanvasGroup.blocksRaycasts = true;
                    Time.timeScale = 0;
                    camera.transform.position = transform.position + offset;
                    camera.gameObject.SetActive(true);
                }
                else
                {
                    isShopOpen = false;
                    shopManager?.SetShopState(false);
                    shopCanvasGroup.alpha = 0;
                    shopCanvasGroup.interactable = false;
                    shopCanvasGroup.blocksRaycasts = false;
                    Time.timeScale = 1;
                    camera.gameObject.SetActive(false);
                }
            }
        }
    }
    void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.gameObject.tag == "Player")
        {
            isIn = true;
            anim.SetBool("IsIn", true);
        }
    }
        void OnTriggerExit2D(Collider2D collider)
    {
        if (collider.gameObject.tag == "Player")
        {
            isIn = false;
            anim.SetBool("IsIn", false);
        }
    }
}
