using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.InputSystem;

public class ItemDestruction : MonoBehaviour,IInteractable
{
    private InputAction _IAPickup;
    public ItemWorld itemWorld;

    [SerializeField] public DialogueObject dialogueObject;
    [SerializeField] private GameObject DB;

    [SerializeField] private GameObject buttonText;


    private void Awake()
    {
        itemWorld = GetComponent<ItemWorld>();
        buttonText.SetActive(false);
    }

    private void OnEnable()
    {
        GameEventsManager.instance.dialogueEvents.onStartingDialogue += DestroyItem;
    }

    private void OnDisable()
    {
        GameEventsManager.instance.dialogueEvents.onStartingDialogue -= DestroyItem;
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
            buttonText.SetActive(true);
            movement.Interactable = this;
        }
    }

    void DestroyItem(DialogueObject dialogue)
    {
        if(dialogue == dialogueObject)
        {
            itemWorld.OnHandlePickupItem();
        }
    }

    //On exiting trigger area player no longer has the option to interact with object.
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent(out Movement movement))
        {
            if (movement.Interactable is ItemDestruction itemDestruction && itemDestruction == this)
            {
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
