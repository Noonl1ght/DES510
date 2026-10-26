using UnityEngine;

public class DialogueActivator : MonoBehaviour,IInteractable
{
    [SerializeField] private DialogueObject dialogueObject;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player") && other.TryGetComponent(out Movement movement))
        {
            movement.Interactable = this;
        }
    }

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

    public void Interact(Movement movement)
    {
        movement.DialogueScript.ShowDialogue(dialogueObject);
    }
}
