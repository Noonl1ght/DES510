using UnityEngine;

public class HIddenAreaCover : MonoBehaviour
{
    GameObject playerRef;
    Animator animator;

    private void Start()
    {
        playerRef = GameObject.FindGameObjectWithTag("Player");
        animator = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject == playerRef)
        {
            animator.SetTrigger("FadeOut");
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject == playerRef)
        {
            animator.SetTrigger("FadeIn");
        }
    }


}
