using UnityEngine;
using System;

public class DialogueEvents
{
    public event Action<DialogueObject> onFinishedDialogue;
    public void FinishedDialogue(DialogueObject dialogueObject)
    {
        onFinishedDialogue?.Invoke(dialogueObject);
    }
}
