using UnityEngine;

public class ScreenTransition : MonoBehaviour
{
    GameObject PlayerRef;
    Animator animator;

    private void Start()
    {
        PlayerRef = GameObject.FindGameObjectWithTag("Player");
        animator = GetComponent<Animator>();
    }

    public void TransitionOut()
    {
        animator.SetTrigger("FadeOut");
    }

    public void TransitionIn()
    {
        animator.SetTrigger("FadeIn");
    }
}
