using UnityEngine;

[System.Serializable]
[CreateAssetMenu(menuName = "Dialogue/DialogueObject")]
public class DialogueObject : ScriptableObject
{
    [SerializeField][TextArea] private string[] dialogue;
    public DialogueData[] data;

    public string[] Dialogue => dialogue;
}
