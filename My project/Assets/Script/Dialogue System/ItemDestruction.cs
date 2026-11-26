using System.Collections.Generic;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class ItemDestruction : MonoBehaviour,IInteractable
{
    private InputAction _IAPickup;

    [Header("References")]
    [SerializeField] public DialogueObject dialogueObject;
    [SerializeField] private GameObject DB;
    [SerializeField] private GameObject buttonText;

    [Header("Prefabs")]
    [SerializeField] GameObject droppedItemPrefab;

    [Header("State")]
    [SerializeField] SerializedDictionary<string, Item> invenotry = new();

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
            /*var droppedItem = other.GetComponent<DroppedItem>();
             if (droppedItem.pickedUp)
            {
                return;
            }
            droppedItem.pickedUp = true;
            AddDictionaryItem(droppedItem.item);
            Destroy(other.gameObject);*/
        }
    }

    private void Update()
    {
        if (DB.activeSelf && InRange) 
        {
            Destroy(this.gameObject);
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

    /*void AddItem(Item item)
    {
        var inventoryId = Guid.NewGuid().ToString();
        inventory.Add(invenotryId, item);
        ui.AddUIItem(inventoryId, item);
    }

    public void DropItem(string inventoryId)
    {
        var droppedItem = Instantiate(droppedItemPrefab, transform.position, Quaternion.identity).GetComponent<DroppedItem>;
        var item = invenotry.GetValueOrDefault(invenotryId);
        droppedItem.Initialize(item);
    }*/

}
