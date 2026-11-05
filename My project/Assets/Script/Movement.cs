using System;
using System.IO;
using Unity.Collections.LowLevel.Unsafe;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UIElements;

public class Movement : MonoBehaviour
{
    //referencing UI dialogue box
    [SerializeField] private DialogueScript dialogueScript;
    [SerializeField] private GameObject Inventory;

    //getter
    public DialogueScript DialogueScript => dialogueScript;

    //using IInteractable to relay interaction data.
    public IInteractable Interactable { get; set; } 

    public static Movement Instance { get; private set; }

    private InputAction _IAPickup;
    private InputAction _IAPMenu;

    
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
        });
        File.WriteAllText(Application.dataPath + "/Saves/saveFile.sav", json);

        string json = File.ReadAllText(Application.dataPath + "/Saves/saveFile.sav");
        SaveObject saveObject = JsonUtility.FromJson<SaveObject>(json);
        Debug.Log(saveObject.position);*/

    }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator.SetFloat("velocityY", -5);
        _IAPickup = InputSystem.actions.FindAction("Interact");
        _IAPMenu = InputSystem.actions.FindAction("Menu");
    }


    private void Update()
    {
        //character can not move till dialogue is done.
        if (dialogueScript.IsOpen)
        {
            velocity = Vector2.zero;
            rb.linearVelocity = Vector2.zero;
            animator.SetFloat("speed", 0);
            return;

        }

        if (_IAPMenu.WasPressedThisFrame())
        {
            if (Time.timeScale == 1)
            {
                Time.timeScale = 0;
            }
            else
            {
                Time.timeScale = 1;
            }

            Inventory.SetActive(!Inventory.activeSelf);
        }
    }

    private void FixedUpdate()
    {
        //character can not move till dialogue is done.
        if (dialogueScript.IsOpen)
            return;

        //On interact button pressed start dialogue.
        if (_IAPickup.IsPressed())
        {
            Interactable?.Interact(movement: this);
        }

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

            //Debug.Log(velocity.x + ", " + velocity.y + ", " + speed);
        }
        else
        {
            animator.SetFloat("speed", 0);
        }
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
}
