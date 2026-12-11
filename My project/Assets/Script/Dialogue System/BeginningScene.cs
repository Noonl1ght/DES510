using UnityEngine;

public class BeginningScene : MonoBehaviour
{
    [SerializeField] private DialogueObject dialogueObject;

    [SerializeField] private DialogueScript dialogueScript;
    [SerializeField] private GameObject tutorial;
    public ItemObject Letter;

    private bool hasTriggered = false;

    private void OnEnable()
    {
        dialogueScript = FindAnyObjectByType<DialogueScript>();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasTriggered) return;
        if (!other.CompareTag("Player")) return;

        Inventory.current.AddItem(Letter);
        hasTriggered = true;
        tutorial.SetActive(false);
        dialogueScript.ShowDialogue(dialogueObject);
        ItemNotification itemNotification = FindAnyObjectByType<ItemNotification>();
        itemNotification.CallNotification(Letter.itemName, false);
    }
}
