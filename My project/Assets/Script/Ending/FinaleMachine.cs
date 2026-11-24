using System.Collections;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using FMODUnity;

public class FinaleMachine : MonoBehaviour,IInteractable
{
    [SerializeField] private DialogueObject DialogueObject;
    [SerializeField] private MonoBehaviour scaleDialogueBehaviour;
    [SerializeField] private MonoBehaviour scaleDialogueCompletedBehaviour;
    private IInteractable ScaleDialogue;
    private IInteractable ScaleDialogueCompleted;
    [SerializeField] private GameObject DB;
    [SerializeField] private GameObject buttonText;
    [SerializeField] private GameObject[] Pages;
    private GameObject FinalGate;
    public GameObject[] DoorToOpen;
    private bool InRange;
    private bool HasOpened = false;
    private bool HasPlayed = false;
    private bool finaleStarted = false;
    private bool finaleHaveSeen = false;
    private ScreenTransition transition;
    private StudioEventEmitter OneShotSoundTrack;
    void Start()
    {
        OneShotSoundTrack = GetComponent<StudioEventEmitter>();
        ScaleDialogue = scaleDialogueBehaviour as IInteractable;
        ScaleDialogueCompleted = scaleDialogueCompletedBehaviour as IInteractable;
        transition = Object.FindAnyObjectByType<ScreenTransition>();
        FinalGate = GameObject.FindGameObjectWithTag("FinalGateGroup");
        GameEventsManager.instance.dialogueEvents.onFinishedDialogue += TriggerDoorOpen;
    }

    void Update()
    {
        if (DB.activeSelf && InRange && !HasPlayed)
        {
            /*foreach (GameObject door in DoorToOpen)
            {
                if (door != null) door.SetActive(false);
            }
            HasOpened = true;*/
            HasPlayed = true;
            OneShotSoundTrack.Play();
        }
        // when player is reading the finale dialogue
        if (!finaleStarted
        && HasOpened
        && InRange
        && CheckPages()
        && DB.activeSelf)
        {
            finaleHaveSeen = true;
        }
        // when player finish reading the finale dialogue, start the finale
        if (finaleHaveSeen
        && !finaleStarted
        && HasOpened
        && InRange
        && CheckPages()
        && !DB.activeSelf)
        {
            finaleStarted = true;
            StartCoroutine(RunFinaleRoutine(transition, FinalGate));
        }
    }

    void TriggerDoorOpen(DialogueObject dialogueObject)
    {
        if (dialogueObject == DialogueObject && !HasOpened)
        {
            foreach (GameObject door in DoorToOpen)
            {
                if (door != null) door.SetActive(false);
            }
            HasOpened = true;
            FMODUnity.RuntimeManager.PlayOneShot("event:/gateDoor");
            Debug.Log("Player finished first dialogue. Open first door activated.");

        }

    }
    bool CheckPages() // Check if all pages are null or inactive
    {
        return Pages.All(p => p == null || !p.activeSelf);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent(out Movement movement))
        {
            if(!HasOpened && !CheckPages())//Open the door when player first enters and show full dialogue
            {
                InRange = true;
                buttonText.SetActive(true);
                movement.Interactable = this;
            }
            if(HasOpened && !CheckPages())//If door has been opened and player enters without all pages, show the scale dialogue
            {
                InRange = true;
                buttonText.SetActive(true);
                movement.Interactable = ScaleDialogue;
            }
            if(HasOpened && CheckPages())//If door has been opened and player enters with all pages, show the scale dialogue completed
            {
                InRange = true;
                buttonText.SetActive(true);
                movement.Interactable = ScaleDialogueCompleted;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent(out Movement movement))
        {
            if (movement.Interactable == (IInteractable)this ||
                movement.Interactable == ScaleDialogue ||
                movement.Interactable == ScaleDialogueCompleted
                )
            {
                InRange = false;
                movement.Interactable = null;
                buttonText.SetActive(false);
            }
        }
    }

    private IEnumerator RunFinaleRoutine(ScreenTransition transition, GameObject finalGate)
    {
        transition.TransitionOut();
        yield return new WaitForSeconds(1f);
        //yield return new WaitForSeconds(transition.FadeOutDuration); 
        transition.TransitionIn();
        if (finalGate != null) finalGate.SetActive(false);
        gameObject.SetActive(false);
    }

    public void Interact(Movement movement)
    {
        movement.DialogueScript.ShowDialogue(DialogueObject);
    }

}
