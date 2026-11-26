using System.Diagnostics;
using UnityEngine;

public class Npc : MonoBehaviour
{
    public NpcPatrol npcPatrol;
    public NpcTalk npcTalk;
    public enum NpcState{Default,Idle,Patrol,Talk};
    public NpcState currentState = NpcState.Patrol;
    public NpcState defaultState;
    void Start()
    {
        defaultState = currentState;
        SwitchState(currentState);
    }
    void SwitchState(NpcState npcState)
    {
        currentState = npcState;
        npcPatrol.enabled = currentState == NpcState.Patrol;
        npcTalk.enabled = currentState == NpcState.Talk;
    }
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            SwitchState(NpcState.Talk);
        }
    }
    void OnTriggerExit2D(Collider2D collision)
    {
             if (collision.gameObject.tag == "Player")
        {
            SwitchState(NpcState.Patrol);
        }
    }

}
