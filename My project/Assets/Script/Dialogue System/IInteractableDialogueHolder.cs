using UnityEngine;

public class IInteractableDialogueHolder : MonoBehaviour, IInteractable
{
    [SerializeField] private DialogueObject dialogueObject;
    public void Interact(Movement movement)
    {
        movement.DialogueScript.ShowDialogue(dialogueObject);
    }
}
