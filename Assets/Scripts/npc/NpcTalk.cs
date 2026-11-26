using UnityEngine;

public class NpcTalk : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator anim;
    public DialogSO dialogSO;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
    }
    void OnEnable()
    {
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;
        anim.Play("npc_idle");
    }
    void OnDisable()
    {
        rb.bodyType = RigidbodyType2D.Dynamic;
    }
    void Update()
    {
        if (Input.GetButtonDown("Interact"))
        {
            if (DialogManager.Instance.isDialogActive == true)
            {
                DialogManager.Instance.AdvanceDialog();
            }
            else
            {
                DialogManager.Instance.StartDialog(dialogSO);
            }
        }
    }
}
