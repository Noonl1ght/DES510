using UnityEngine;
using System;
[System.Serializable]
public class DialogueEvents
{
    public event Action<DialogueObject> onStartingDialogue;
    public void StartingDialogue(DialogueObject dialogueObject)
    {
        onStartingDialogue?.Invoke(dialogueObject);
    }

    public event Action<DialogueObject> onFinishedDialogue;
    public void FinishedDialogue(DialogueObject dialogueObject)
    {
        onFinishedDialogue?.Invoke(dialogueObject);
    }
}
