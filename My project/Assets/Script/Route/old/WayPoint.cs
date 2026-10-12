using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Waypoint : MonoBehaviour
{
    [Header("Enemy")]
    public EnemyPatrol enemy;          // controls 1 enemy

    [Header("Data To Provide")]
    public Vector2 nextPoint;          // next waypoint position
    [Range(0,120)]public float waitTime = 0;        // wait time at current waypoint

    void Reset()
    {
        // set the collider to be a trigger so that it can detect when the enemy enters
        var col = GetComponent<Collider2D>();
        if (col != null) col.isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // only respond to the enemy that is assigned to this waypoint
        if (enemy == null) return;
        if (other.gameObject != enemy.gameObject) return;

        // change the enemy's next waypoint and wait time to the values specified in this waypoint
        enemy.NextWaypoint = nextPoint;
        enemy.WaitTime = waitTime;
    }
}