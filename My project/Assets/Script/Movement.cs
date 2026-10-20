using System;
using System.IO;
using Unity.Collections.LowLevel.Unsafe;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UIElements;
using System.Collections.Generic;

public class Movement : MonoBehaviour
{

    public static Movement Instance { get; private set; }
    public TextMeshProUGUI toInteract;
    private InputAction _IAPickup;

    
    Rigidbody2D rb;
    Vector2 moveInput;
    private InputAction Interact;
    [SerializeField]Animator animator;
    [SerializeField] float movSpeed;
    Vector2 velocity = Vector2.zero;
    

    private void Awake()
    {
        /*Instance = this;

        string json = JsonUtility.ToJson(new SaveObject
        {
            position = transform.position,
        });*/

    }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator.SetFloat("velocityY", -5);
        _IAPickup = InputSystem.actions.FindAction("Interact");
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

    void SettoInteract()
    {
        toInteract.text = "Press E to interact";
    }

    void outOfRange()
    {
        toInteract.text = "";
    }

    /*public class SaveObject
    {
        public Vector2 position;
    }

    public SaveObject Save()
    {
        return new SaveObject
        {
            position = transform.position,
        };
    }

    public void Load(SaveObject saveObject)
    {
        transform.position = saveObject.position;
    }*/


    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "items")
        {
            SettoInteract();
            if (_IAPickup.IsPressed())
            {
                Debug.Log("key was pressed");
            }
        }        

    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        
    }
}
