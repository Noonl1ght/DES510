using UnityEngine;

public class ChaseSceneDirector : MonoBehaviour
{
    private EnemyPathFindingRoute PathFinding;
    private GameObject PatrolRoute;
    private GameObject Player;
    private bool HasReset;
    private EnemyResetPlayer Reset;

    void Start()
    {
        PathFinding = FindAnyObjectByType<EnemyPathFindingRoute>();
        PatrolRoute = FindAnyObjectByType<EnemyRoute>()?.gameObject;
        Player = GameObject.FindWithTag("Player");
        Reset = FindAnyObjectByType<EnemyResetPlayer>();
        Reset.OnPlayerRespawned += HandleRespawned;
    }

    void HandleRespawned()
    {
        Debug.Log("Player has respawned. Resetting enemy behavior.");
        ResetEnemy();
    }
    void ResetEnemy()
    {
        PathFinding.enabled = false;
        PatrolRoute.SetActive(true) ;
    }
}
