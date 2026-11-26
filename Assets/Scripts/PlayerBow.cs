using Unity.Mathematics;
using UnityEngine.XR;
using UnityEngine;
using static UnityEngine.Rendering.VirtualTexturing.Debugging;
using UnityEditor.Experimental.GraphView;

public class PlayerBow : MonoBehaviour
{
    public Transform launchPoint;
    public GameObject arrowPrefab;
    private Vector2 aimdirection = Vector2.right;
    public float bowCoolDown=0.5f;
    public float bowCoolDownTimer = 0.5f;
    public Animator anim;
    public PlayerMovement playerMovement;
    void OnEnable()
    {
        anim.SetLayerWeight(0, 0);
        anim.SetLayerWeight(1, 1);
    }
     void OnDisable()
    {
        anim.SetLayerWeight(0, 1);
        anim.SetLayerWeight(1, 0);
    }
    void Update()
    {
        if (bowCoolDownTimer <=0)
        {
            // 射击动作期间锁定方向：按别的方向键不再改变瞄准与动作
            if (!playerMovement.isShooting)
            {
                HandleAiming();
            }
            if (Input.GetButtonDown("shoot"))
            {
                playerMovement.isShooting = true;
                anim.SetBool("isshooting", true);
            }
        }
        else
        {
            bowCoolDownTimer -= Time.deltaTime;
        }

    }
    void Shoot()
    {
        if (bowCoolDownTimer <= 0)
        {
        Arrow arrow = Instantiate(arrowPrefab, launchPoint.position, quaternion.identity).GetComponent<Arrow>();
        arrow.direction = aimdirection;
        bowCoolDownTimer = bowCoolDown;
        anim.SetBool("isshooting", false);
            playerMovement.isShooting = false;
        }
   
    }
    void HandleAiming()
    {

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        if (h != 0 || v != 0)
        {
            aimdirection = new Vector2(h, v).normalized;
            anim.SetFloat("aimX", aimdirection.x);
            anim.SetFloat("aimY", aimdirection.y);
        }

    }
}
