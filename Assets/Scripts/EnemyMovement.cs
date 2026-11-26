using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class EnemyMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    int facingDirection = 1;
private Transform player;
public LayerMask playerLayer;
private Animator anim;
private EnemyState currentState;

private float attackcooldownTimer;
public Transform checkpoint;
public float checkpointRadius=5f;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
       if(attackcooldownTimer > 0)
        {
            attackcooldownTimer -= Time.deltaTime;
        }
       if(currentState != EnemyState.KnockedBack)
        {
            CheckForPlayer();
        if(currentState == EnemyState.Idle)
        {
            rb.linearVelocity = Vector2.zero;
        }
        if(currentState == EnemyState.Chase)
        {
            Chase();
        }  
        else if(currentState == EnemyState.Attack)
        {
            rb.linearVelocity = Vector2.zero;
        }
        } 
    }
    void Chase()    
    {
      
         if(player.transform.position.x > transform.position.x && transform.localScale.x < 0)
            {
                flip();
            }
            else if(player.transform.position.x < transform.position.x && transform.localScale.x > 0)
            {
                flip();
            }
        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = direction * StatsManager.Instance.enemyMoveSpeed;
    }
    public void CheckForPlayer(){
        Collider2D[] hitPlayers = Physics2D.OverlapCircleAll(checkpoint.position, checkpointRadius, playerLayer);
        if(hitPlayers.Length > 0)
        {
            player = hitPlayers[0].transform;
       if(Vector2.Distance(player.position, transform.position) <= StatsManager.Instance.enemyAttackDistance&& attackcooldownTimer <= 0)
        {
            attackcooldownTimer = StatsManager.Instance.enemyAttackCooldown;
            ChangeState(EnemyState.Attack);
        }
        else if(Vector2.Distance(player.position, transform.position) > StatsManager.Instance.enemyAttackDistance&&currentState != EnemyState.Attack)
        {
            ChangeState(EnemyState.Chase);
        }
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
            ChangeState(EnemyState.Idle);
        }
    }
   
    void flip()
    {
        facingDirection *= -1;
        Vector3 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;
    }
    public void ChangeState(EnemyState newState)
    {
       if(currentState == EnemyState.Idle)
        {
            anim.SetBool("isidleing", false);
        }
        else if(currentState == EnemyState.Chase)
        {
            anim.SetBool("ischasing", false);
        }
        else if(currentState == EnemyState.Attack)
        {
            anim.SetBool("isattacking", false);
        }
      currentState = newState;
        if(currentState == EnemyState.Idle)
        {
            anim.SetBool("isidleing", true);
        }
        else if(currentState == EnemyState.Chase)
        {
            anim.SetBool("ischasing", true);
        }
        else if(currentState == EnemyState.Attack)
        {
            anim.SetBool("isattacking", true);
        }
        
    }
}
public enum EnemyState
{
    Idle,
    Chase,
    Attack,
    KnockedBack
}