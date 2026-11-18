using UnityEngine;

public class ChildAreaCover : MonoBehaviour
{
    //Just put 1 big one over the base cover as a child object, the base will get reference by itself, and the base cover has a mask so this won't block the hidden area.
    Animator animator;
    private void Start()
    {
        animator = GetComponent<Animator>();
        animator.SetTrigger("FadeOut");

    }

    public void HideOutside()
    {
        animator.SetTrigger("FadeIn");
    }

    public void ShowOutside()
    {
        animator.SetTrigger("FadeOut");
    }
}
