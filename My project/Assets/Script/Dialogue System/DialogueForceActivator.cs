using UnityEngine;

public class DialogueForceActivator : MonoBehaviour
{
    [SerializeField] private DialogueObject dialogueObject;

    [SerializeField] private DialogueScript dialogueScript;

    private bool hasTriggered = false;

    private void OnEnable()
    {
        dialogueScript = FindAnyObjectByType<DialogueScript>();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasTriggered) return;
        if (!other.CompareTag("Player")) return;

        hasTriggered = true;
        dialogueScript.ShowDialogue(dialogueObject);
    }

    // for re-triggering
    /*private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            hasTriggered = false;
    }*/
}