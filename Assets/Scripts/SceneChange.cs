using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChange : MonoBehaviour
{
    public string scene;
    public Animator anim;
    public Vector2 playerPosition;
    public Transform player;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            player = collision.transform;
            anim.Play("fadetowhite");
            StartCoroutine(DelayFade());
            
        }
    }
    IEnumerator DelayFade()
    {
        yield return new WaitForSeconds(.5f);
        player.position = playerPosition;
        SceneManager.LoadScene(scene);
    }
}
