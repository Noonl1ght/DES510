using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    Rigidbody2D rb;
    Animator anim;
    [SerializeField] float movSpeed;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        rb.linearVelocityX = Input.GetAxisRaw("Horizontal");
        rb.linearVelocityY = Input.GetAxisRaw("Vertical");
    }
}
