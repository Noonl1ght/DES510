using UnityEngine;

public class EnemyResetPlayer : MonoBehaviour
{
    public FOV_2 FOV;
    public GameObject Player;
    public GameObject RespawnPoint;
    private Collider2D enemyCollider;
    private Collider2D playerCollider;

    void Start()
    {
        // get 2 colliders
        enemyCollider = GetComponent<Collider2D>();
        playerCollider = Player.GetComponent<Collider2D>();
    }


    void Update()
    {
    if (FOV.CanSeePlayer || Physics2D.IsTouching(enemyCollider, playerCollider)) // if spoted or toching player, player is dead
        {
            ResetPlayer();
        }
    }
    void ResetPlayer()
    {
        Player.transform.position = RespawnPoint.transform.position;
    }
}
