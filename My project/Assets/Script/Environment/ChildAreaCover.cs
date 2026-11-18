using UnityEngine;

public class ChildAreaCover : MonoBehaviour
{
    //Just put this as a child object of HiddenAreaCover to hide the outside area, the script will do the rest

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
