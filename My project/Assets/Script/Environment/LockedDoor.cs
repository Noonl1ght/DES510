using FMODUnity;
using System.Collections;
using UnityEngine;
using UnityEngine.Playables;

public class LockedDoor : MonoBehaviour,IInteractable
{
    [SerializeField] private DialogueObject noKeyDialogueObject;
    [SerializeField] private DialogueObject hasKeyDialogueObject;
    [SerializeField] private DialogueObject UnlockedDialogueObject;

    [SerializeField] private GameObject buttonText;
    [SerializeField] private GameObject Key;
    [SerializeField] private GameObject lockedDoorObject; 
    [SerializeField] private GameObject doorRemains;

    [SerializeField] ScreenTransition transition;

    bool hasKey = false;
    Movement playerMovement;
    public ItemObject referenceItem;
    public ItemObject newItem;

    private void OnEnable()
    {
        GameEventsManager.instance.dialogueEvents.onFinishedDialogue += FinishedDialogue;
    }

    private void OnDisable()
    {
        GameEventsManager.instance.dialogueEvents.onFinishedDialogue -= FinishedDialogue;
    }

    void Awake()
    {
        buttonText.SetActive(false);
        doorRemains.SetActive(false);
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

    void FixedUpdate()
    {
        if(Key == null)
        {
            hasKey = true;
        }
    }

    //On exiting trigger area player no longer has the option to interact with object.
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent(out Movement movement))
        {
            movement.Interactable = null;
            buttonText.SetActive(false);
        }
    }

    //Referencing movment and Dialogue Script to interact with object.
    public void Interact(Movement movement)
    {
        playerMovement = movement;

        if (!hasKey)
        {
            playerMovement.DialogueScript.ShowDialogue(noKeyDialogueObject);
            return;
        }

        playerMovement.DialogueScript.ShowDialogue(hasKeyDialogueObject);
    }

    private void FinishedDialogue(DialogueObject dialogueObject)
    {
        if(dialogueObject == hasKeyDialogueObject)
        {
            FindAnyObjectByType<Movement>().Interactable = null;
            buttonText.SetActive(false);
            GetComponent<Collider2D>().enabled = false;

            Inventory.current.Remove(referenceItem);
            Inventory.current.AddItem(newItem);
            StartCoroutine(PlayDisappearAnimation());
        }
        if(dialogueObject == UnlockedDialogueObject)
        {
            this.enabled = false;
            
        }
    }

    private void ShowUnlockedDialogue()
    {
        playerMovement.DialogueScript.ShowDialogue(UnlockedDialogueObject);

        ItemNotification itemNotification = FindAnyObjectByType<ItemNotification>();
        itemNotification.CallNotification(newItem.itemName, false);
    }

    IEnumerator PlayDisappearAnimation()
    {
        FMODUnity.RuntimeManager.PlayOneShot("event:/cowSeeSquish");

        transition.TransitionOut();
        yield return new WaitForSeconds(1);

        lockedDoorObject.SetActive(false);
        doorRemains.SetActive(true);

        FMODUnity.RuntimeManager.PlayOneShot("event:/cowFall");

        transition.TransitionIn();
        yield return new WaitForSeconds(2);

        ShowUnlockedDialogue();
    }
}
