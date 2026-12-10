using System.Collections;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using FMODUnity;

public class FinaleMachine : MonoBehaviour,IInteractable
{
    [Header("Dialogue")]
    [SerializeField] private DialogueObject firstInteractDialogue;
    [SerializeField] private DialogueObject hasInterectedDialogue;
    [SerializeField] private DialogueObject finalDialogue;

    [Header("References")]
    [SerializeField] private GameObject buttonText;
    [SerializeField] private GameObject[] Pages;
    [SerializeField ]private GameObject FinalGate;
    [SerializeField ]private GameObject BrokenGate;
    [SerializeField] GameObject door;
    public ItemObject referenceItem;
    public ItemObject newItem;


    private bool HasOpened = false;
    private ScreenTransition transition;
    private StudioEventEmitter OneShotSoundTrack;


    private void OnEnable()
    {
        GameEventsManager.instance.dialogueEvents.onStartingDialogue += StartedDialogue;
        GameEventsManager.instance.dialogueEvents.onFinishedDialogue += FinishedDialogue;
    }

    private void OnDisable()
    {
        GameEventsManager.instance.dialogueEvents.onStartingDialogue -= StartedDialogue;
        GameEventsManager.instance.dialogueEvents.onFinishedDialogue -= FinishedDialogue;
    }
    void Start()
    {
        OneShotSoundTrack = GetComponent<StudioEventEmitter>();

        transition = Object.FindAnyObjectByType<ScreenTransition>();
    }

    void StartedDialogue(DialogueObject dialogueObject)
    {
        if(dialogueObject == firstInteractDialogue)
        {      
            OneShotSoundTrack.Play();
        }
    }
    void FinishedDialogue(DialogueObject dialogueObject)
    {
        if(dialogueObject == firstInteractDialogue)
        {
            door.SetActive(false);
            HasOpened = true;
            FMODUnity.RuntimeManager.PlayOneShot("event:/gateDoor");
        }
        if(dialogueObject == finalDialogue)
        {
            StartCoroutine(RunFinaleRoutine());
        }
    }

    bool HasCollectedAllPages() // Check if all pages are null or inactive
    {
        foreach (GameObject page in Pages)
        {
            if(page != null)
            {
                return false;
            }
        }
        return true;
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent(out Movement movement))
        {
            movement.Interactable = this;
            buttonText.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent(out Movement movement))
        {
            movement.Interactable = null;
            buttonText.SetActive(false);
        }
    }

    private IEnumerator RunFinaleRoutine()
    {
        transition.TransitionOut();
        yield return new WaitForSeconds(1f);
        //yield return new WaitForSeconds(transition.FadeOutDuration); 
        transition.TransitionIn();
        if (FinalGate != null) FinalGate.SetActive(false);
        if (BrokenGate != null) BrokenGate.SetActive(true);
        gameObject.SetActive(false);
        FMODUnity.RuntimeManager.PlayOneShot("event:/StoneCrumble"); 
    }

    public void Interact(Movement movement)
    {
        Debug.Log("Talking to statue");

        if (!HasOpened && !HasCollectedAllPages())//Open the door when player first enters and show full dialogue
        {
            movement.DialogueScript.ShowDialogue(firstInteractDialogue);
        }
        if (HasOpened && !HasCollectedAllPages())//If door has been opened and player enters without all pages, show the scale dialogue
        {
            movement.DialogueScript.ShowDialogue(hasInterectedDialogue);
        }
        if (HasOpened && HasCollectedAllPages())//If door has been opened and player enters with all pages, show the scale dialogue completed
        {
            Inventory.current.Remove(referenceItem);
            Inventory.current.AddItem(newItem);
            movement.DialogueScript.ShowDialogue(finalDialogue);
            ItemNotification itemNotification = FindAnyObjectByType<ItemNotification>();
            itemNotification.CallNotification(newItem.itemName, false);
        }
    }

}
