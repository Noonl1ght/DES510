using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    Rigidbody2D rb;
    Vector2 moveInput;
    [SerializeField]Animator animator;
    [SerializeField] float movSpeed;
    Vector2 velocity = Vector2.zero;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator.SetFloat("velocityY", -5);
    }

    private void Update()
    {
        velocity = movSpeed * moveInput;
        rb.linearVelocity = velocity;
        UpdateAnimation();
    }

    public void Move(InputAction.CallbackContext inputContext)
    {
        moveInput = inputContext.ReadValue<Vector2>();
    }

    private void UpdateAnimation()
    {
        float speed = Vector3.Magnitude(rb.linearVelocity);

        if (velocity.x != 0 || velocity.y != 0)
        {

            animator.SetFloat("velocityX", velocity.x);
            animator.SetFloat("velocityY", velocity.y);
            animator.SetFloat("speed", speed);

            Debug.Log(velocity.x + ", " + velocity.y + ", " + speed);
        }
        else
        {
            animator.SetFloat("speed", 0);
        }
    }
}
