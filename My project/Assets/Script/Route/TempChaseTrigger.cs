using UnityEngine;

public class TempChaseTrigger : MonoBehaviour
{
    public EnemyPathFindingRoute EnemyPathFindingRoute;
    private bool isTriggered = false;
    private EnemyResetPlayer Reset;
    void Start()
    {
        if (EnemyPathFindingRoute == null)
        {
            Debug.LogError("EnemyPathFindingRoute is not assigned in the inspector.");
        }
        Reset = FindAnyObjectByType<EnemyResetPlayer>();
        Reset.OnPlayerRespawned += HandleRespawned;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !isTriggered)
        {
            isTriggered = true;
            EnemyPathFindingRoute.enabled = true;
            Debug.Log("Player collided with the trigger. Enemy pathfinding route activated.");
        }
    }

    private void HandleRespawned()
    {
        isTriggered = false;
    }
}
