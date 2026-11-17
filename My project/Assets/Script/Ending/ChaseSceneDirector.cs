using UnityEngine;

public class ChaseSceneDirector : MonoBehaviour
{
    private EnemyPathFindingRoute PathFinding;
    private EnemyRoute PatrolRoute;
    private GameObject Player;
    private bool HasReset;
    private EnemyResetPlayer Reset;
    void OnEnable() { Reset.OnPlayerRespawned += HandleRespawned; }

    void Start()
    {
        PathFinding = FindAnyObjectByType<EnemyPathFindingRoute>();
        PatrolRoute = FindAnyObjectByType<EnemyRoute>();
        Player = GameObject.FindWithTag("Player");
        Reset = FindAnyObjectByType<EnemyResetPlayer>();
    }

    void HandleRespawned()
    {
        ResetEnemy();
    }
    void ResetEnemy()
    {
        PathFinding.enabled = false;
        PatrolRoute.enabled = true;
    }
}
