using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class WayPointWithConnections : MonoBehaviour
{
    public float waitTime = 1f;// set enemy wait time at this waypoint
    [Range(1,200)]public float rotateSpeed = 0f;
    [Range(0, 360)] public float ViewDirection1 = 0f; // changes enemy view direction
    [Range(0, 360)] public float ViewDirection2 = 0f;
    private EnemyRoute route;

    public void Init(EnemyRoute rt) // when init, set the route that this waypoint belongs to
    {
        route = rt;
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        //Debug.Log($"{name}: {other.name} entered way point");
        var ep = other.GetComponent<EnemyPatrol>();
        if (ep == null) return;
        if (ep != route.enemy) return;
        route?.OnReach(this); // report to the parent route this wp has been reached
    }
}