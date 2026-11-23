using UnityEngine;

public class TempChaseTrigger : MonoBehaviour
{
    public EnemyPathFindingRoute EnemyPathFindingRoute;
    private bool isTriggered = false;
    private EnemyResetPlayer[] allResets;
    private bool PreyOnTrap = false;//player is in area
    void Start()
    {
        if (EnemyPathFindingRoute == null)
        {
            Debug.LogError("EnemyPathFindingRoute is not assigned in the inspector.");
        }
        allResets = FindObjectsByType<EnemyResetPlayer>();
        foreach (var r in allResets)
            r.OnPlayerRespawned += HandleRespawned;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !isTriggered)
        {
            PreyOnTrap = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && PreyOnTrap)
        {
            PreyOnTrap = false;
            isTriggered = true;
            EnemyPathFindingRoute.enabled = true;
            Debug.Log("Player exited the trigger area. Enemy pathfinding route activated.");
        }
    }

    private void HandleRespawned(EnemyResetPlayer source)
    {
        isTriggered = false;
    }
}
