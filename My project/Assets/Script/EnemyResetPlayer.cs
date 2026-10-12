using UnityEngine;

public class EnemyResetPlayer : MonoBehaviour
{
    public FOV_2 FOV;
    public GameObject Player;
    public GameObject RespawnPoint;
    void Update()
    {
    if (FOV.CanSeePlayer)
        {
            ResetPlayer();
        }
    }
    void ResetPlayer()
    {
        Player.transform.position = RespawnPoint.transform.position;
    }
}
