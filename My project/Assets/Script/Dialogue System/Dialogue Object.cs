using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
[System.Serializable]
[CreateAssetMenu(menuName = "Dialogue/DialogueObject")]
public class DialogueObject : ScriptableObject
{
    [SerializeField][TextArea] private string[] dialogue;
    public List<DialogueData> data;

    public string[] Dialogue => dialogue;
}
