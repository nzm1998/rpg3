using UnityEngine;
using System.Collections;
public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public int facingDirection = 1;
public Animator anim;
    public bool isKnockedback = false;
    public bool isShooting;
public PlayerCombat playerCombat;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }
    void FixedUpdate()
    {
        if (isShooting)
        {
            rb.linearVelocity = Vector2.zero;
        }
        else if (isKnockedback==false)
        {
          float horizontalInput = Input.GetAxis("Horizontal");
     float verticalInput = Input.GetAxis("Vertical"); 
     if (horizontalInput > 0&& transform.localScale.x < 0)
     {
        flip();
     }
     else if (horizontalInput < 0 && transform.localScale.x > 0)
     {
        flip();
     }
    
     rb.linearVelocity = new Vector2(horizontalInput, verticalInput).normalized * StatsManager.Instance.speed;
    anim.SetFloat("horizontal", Mathf.Abs(horizontalInput));
    anim.SetFloat("vertical", Mathf.Abs(verticalInput));
        }
     
    }
    void flip()
    {
        facingDirection *= -1;
        Vector3 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;
    }
    public void Knockback(Transform enemy,float force,float stuntime)
    {
        isKnockedback = true;
        Vector2 knockbackDirection = (transform.position - enemy.position).normalized;
        rb.linearVelocity = knockbackDirection * force;
        StartCoroutine(KnockbackCoroutine(stuntime));
    }
    IEnumerator KnockbackCoroutine(float duration)
    {
        yield return new WaitForSeconds(duration);
        rb.linearVelocity = Vector2.zero;
        isKnockedback = false;
    }
}
