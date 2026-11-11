using UnityEngine;

public class TempChaseTrigger : MonoBehaviour
{
    public EnemyPathFindingRoute EnemyPathFindingRoute;
    private bool isTriggered = false;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !isTriggered)
        {
            isTriggered = true;
            EnemyPathFindingRoute.enabled = true;
            Debug.Log("Player collided with the trigger. Enemy pathfinding route activated.");
        }
    }
}
