using UnityEngine;
using UnityEngine.InputSystem;

public class FinaleMachine : MonoBehaviour,IInteractable
{
    [SerializeField] private DialogueObject dialogueObject;
    [SerializeField] private GameObject DB;
    [SerializeField] private GameObject buttonText;
    private bool InRange;
    private bool HasOpened = false;
    public GameObject[] DoorToOpen;
    void Start()
    {
    }

    void Update()
    {
        if (DB.activeSelf && InRange && !HasOpened)
        {
            foreach (GameObject door in DoorToOpen)
            {
                if (door != null) door.SetActive(false);
            }
            HasOpened = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent(out Movement movement))
        {
            InRange = true;
            buttonText.SetActive(true);
            movement.Interactable = this;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent(out Movement movement))
        {
            if (movement.Interactable is FinaleMachine finaleMachine && finaleMachine == this)
            {
                InRange = false;
                movement.Interactable = null;
                buttonText.SetActive(false);
            }
        }
    }

    public void Interact(Movement movement)
    {
        movement.DialogueScript.ShowDialogue(dialogueObject);
    }
}
