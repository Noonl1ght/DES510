using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class WayPointWithConnections : MonoBehaviour
{
    public float waitTime = 1f;
    private EnemyRoute route;

    public void Init(EnemyRoute r) => route = r;

    void OnTriggerEnter2D(Collider2D other)
    {
        var e = other.GetComponentInParent<EnemyPatrol>();
        if (e == null) return;
        if (e != route.enemy) return;
        route?.OnReach(this);
    }
}