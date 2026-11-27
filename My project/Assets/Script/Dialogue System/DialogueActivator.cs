using UnityEngine;
using UnityEngine.Rendering;

public class DialogueActivator : MonoBehaviour,IInteractable
{
    //referencing UI text to print in dialogue box.
    [Header("References")]
    [SerializeField] private DialogueObject dialogueObject;
    [SerializeField] private GameObject buttonText;

    void Awake()
    {
        buttonText.SetActive(false);
    }

    //On entering trigger area around object allow player to interact with object.
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player") && other.TryGetComponent(out Movement movement))
        {
            buttonText.SetActive(true);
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
