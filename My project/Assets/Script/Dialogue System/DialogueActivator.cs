using UnityEngine;

public class DialogueActivator : MonoBehaviour,IInteractable
{
    //referencing UI text to print in dialogue box.
    [SerializeField] private DialogueObject dialogueObject;

    //On entering trigger area around object allow player to interact with object.
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player") && other.TryGetComponent(out Movement movement))
        {
            movement.Interactable = this;
        }
    }

    //On exiting trigger area player no longer has the option to interact with object.
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent(out Movement movement))
        {
            if (movement.Interactable is DialogueActivator dialogueActivator && dialogueActivator == this)
            {
                movement.Interactable = null;
            }
        }
    }

    //Referencing movment and Dialogue Script to interact with object.
    public void Interact(Movement movement)
    {
        movement.DialogueScript.ShowDialogue(dialogueObject);
    }
}
