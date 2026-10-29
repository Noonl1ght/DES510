using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.InputSystem;

public class ItemDestruction : MonoBehaviour,IInteractable
{
    private InputAction _IAPickup;

    [SerializeField] private DialogueObject dialogueObject;
    [SerializeField] private GameObject DB;

    [SerializeField] private GameObject buttonText;

    private bool InRange;

    void Awake()
    {
        buttonText.SetActive(false);
    }

    void Start()
    {
        _IAPickup = InputSystem.actions.FindAction("Interact");
    }

    //On entering trigger area around object allow player to interact with object.
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent(out Movement movement))
        {
            InRange = true;
            buttonText.SetActive(true);
            movement.Interactable = this;
            Debug.Log("pivking");
        }
    }

    private void Update()
    {
        if (DB.activeSelf && InRange) 
        {
            Destroy(this.gameObject);
            Debug.Log("destroy");
        }
    }

    //On exiting trigger area player no longer has the option to interact with object.
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent(out Movement movement))
        {
            if (movement.Interactable is ItemDestruction itemDestruction && itemDestruction == this)
            {
                InRange = false;
                movement.Interactable = null;
                buttonText.SetActive(false);
            }
        }
    }

    //Referencing movment and Dialogue Script to interact with object.
    public void Interact(Movement movement)
    {
        movement.DialogueScript.ShowDialogue(dialogueObject);
    }

}
