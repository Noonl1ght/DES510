using UnityEngine;


[CreateAssetMenu(menuName = "Dialogue/DialogueObject", order = 1)]
public class DialogueObject : ScriptableObject
{
    [SerializeField][TextArea] private string[] dialogue;

    public string[] Dialogue => dialogue;

    public string id;
    public Sprite icon;
}
