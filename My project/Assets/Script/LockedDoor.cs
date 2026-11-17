using System.Collections;
using UnityEngine;
using FMODUnity;

public class LockedDoor : MonoBehaviour,IInteractable
{
    [SerializeField] private DialogueObject noKeyDialogueObject;
    [SerializeField] private DialogueObject hasKeyDialogueObject;

    [SerializeField] private GameObject buttonText;

    [SerializeField] private GameObject Key;

    [SerializeField] private GameObject DB;

    [SerializeField] ScreenTransition transition;
    bool isTransition = false;
    private bool InRange;

    void Awake()
    {
        buttonText.SetActive(false);
    }

    //On entering trigger area around object allow player to interact with object.
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent(out Movement movement))
        {
            InRange = true;
            buttonText.SetActive(true);
            movement.Interactable = this;
        }
    }

    void FixedUpdate()
    {
        if (Key == null && DB.activeSelf && !isTransition && InRange)
        {
            isTransition = true;
            StartCoroutine(WaitForTransition());
            transition.TransitionOut();
        }
    }

    //On exiting trigger area player no longer has the option to interact with object.
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent(out Movement movement))
        {
            if (movement.Interactable is LockedDoor lockedDoor && lockedDoor == this)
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
        if (Key == null)
        {
            FMODUnity.RuntimeManager.PlayOneShot("event:/cowSeeSquish");
            movement.DialogueScript.ShowDialogue(hasKeyDialogueObject);
            
        }
        else
        {
            movement.DialogueScript.ShowDialogue(noKeyDialogueObject);

        }
    }

    IEnumerator WaitForTransition()
    {
        yield return new WaitForSeconds(1);
        gameObject.SetActive(false);
        transition.TransitionIn();
    }
}
