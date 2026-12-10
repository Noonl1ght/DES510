using TMPro;
using UnityEngine;
using FMODUnity;

public class ItemNotification : MonoBehaviour
{
    Animator animator;
    [SerializeField]TMP_Text notificationText;
    bool waitingForDialogue;
    string itemName;
    private void OnEnable()
    {
        GameEventsManager.instance.dialogueEvents.onFinishedDialogue += OnFinishedDialogue;
    }
    private void OnDisable()
    {
        GameEventsManager.instance.dialogueEvents.onFinishedDialogue -= OnFinishedDialogue;
    }
    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void CallNotification(string name, bool overrideWaitForDialogue)
    {
        itemName = name;
        if (overrideWaitForDialogue)
        {
            SendNotification();
            return;
        }
        waitingForDialogue = true;
    }
    private void OnFinishedDialogue(DialogueObject dialogue)
    {
        if (waitingForDialogue)
        {
            SendNotification();
            waitingForDialogue = false;
        }
    }
    private void SendNotification()
    {
        FMODUnity.RuntimeManager.PlayOneShot("event:/UI/loadingSound");
        notificationText.text = itemName;
        animator.SetTrigger("SendNotification");
    }

    
}
