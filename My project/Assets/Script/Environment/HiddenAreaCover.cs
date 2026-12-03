using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class HiddenAreaCover : MonoBehaviour
{
    GameObject playerRef;
    Animator animator;
    ChildAreaCover childAreaCover;

    private void Start()
    {
        playerRef = GameObject.FindGameObjectWithTag("CameraTrack");
        animator = GetComponent<Animator>();
        childAreaCover = GetComponentInChildren<ChildAreaCover>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject == playerRef)
        {
            animator.SetTrigger("FadeOut");
            if(childAreaCover != null)
                childAreaCover.HideOutside();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject == playerRef)
        {
            animator.SetTrigger("FadeIn");
            if(childAreaCover != null)
                childAreaCover.ShowOutside();
        }
    }


}
