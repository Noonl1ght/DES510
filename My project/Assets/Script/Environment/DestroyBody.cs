using UnityEngine;
using FMODUnity;
using Unity.VisualScripting;

public class DestroyBody : MonoBehaviour
{
    [SerializeField]GameObject blood;
    [SerializeField]GameObject body;
    [SerializeField] ItemDestruction keyItem;
    DialogueObject keyItemDialogue;

    private void OnEnable()
    {
        GameEventsManager.instance.dialogueEvents.onFinishedDialogue += MoveBody;
    }

    private void OnDisable()
    {
        GameEventsManager.instance.dialogueEvents.onFinishedDialogue -= MoveBody;

    }
    private void Awake()
    {
        blood.SetActive(false);
        body.SetActive(false);
        keyItemDialogue = keyItem.dialogueObject;
    }

    private void MoveBody(DialogueObject dialogueObject)
    {
        if(dialogueObject == keyItemDialogue)
        {
            blood.gameObject.SetActive(true);
            body.gameObject.SetActive(true);
            FMODUnity.RuntimeManager.PlayOneShot("event:/BodyDrag");

            this.gameObject.SetActive(false);
        }
    }
}
