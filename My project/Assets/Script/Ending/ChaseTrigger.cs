using UnityEditor.Analytics;
using UnityEngine;

public class ChaseTrigger : MonoBehaviour
{
    public EnemyPathFindingRoute EnemyPathFindingRoute;
    [SerializeField] private GameObject Collectable;
    [SerializeField] private DialogueObject TargetDialogue;
    private void OnEnable()
    {
        GameEventsManager.instance.dialogueEvents.onFinishedDialogue += TriggerChase;
    }

    private void OnDisable()
    {
        GameEventsManager.instance.dialogueEvents.onFinishedDialogue -= TriggerChase;
    }

    void TriggerChase(DialogueObject dialogueObject)
    {
        Debug.Log("recieved dialogue end");
        if (dialogueObject == TargetDialogue)
        {
            EnemyPathFindingRoute.enabled = true;
            Debug.Log("Player exited the trigger area. Enemy pathfinding route activated.");

        }
    }
}
