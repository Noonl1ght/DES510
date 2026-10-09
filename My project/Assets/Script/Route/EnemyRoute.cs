using System.Collections.Generic;
using UnityEngine;

public class EnemyRoute : MonoBehaviour
{
    public enum Mode { Loop, PingPong } // mode of current route
    public Mode mode = Mode.Loop;

    public EnemyPatrol enemy;

    private List<WayPointWithConnections> points = new();
    private int currentIndex = 0;
    private int dir = 1;

    void Awake()
    {
        foreach (Transform c in transform)
            if (c.TryGetComponent<WayPointWithConnections>(out var w))
            {
                points.Add(w);
                w.Init(this);
            }
    }

    void Start()
    {
        if (enemy == null || points.Count == 0)
        {
            Debug.LogError($"{name}: no enemy or no waypoint");
            enabled = false;
            return;
        }

        enemy.transform.position = points[0].transform.position;
        currentIndex = points.Count > 1 ? 1 : 0;
        dir = 1;
        enemy.WaitTime = points[0].waitTime;
        enemy.NextWaypoint = points[currentIndex].transform.position;
    }

    public void OnReach(WayPointWithConnections w)
    {
        int n = points.Count;

        if (mode == Mode.Loop)
        {
            currentIndex = (currentIndex + 1) % n;
        }
        else
        {
            int next = currentIndex + dir;
            if (next < 0 || next >= n)
            {
                dir = -dir;
                next = currentIndex + dir;
            }
            currentIndex = next;
        }

        enemy.WaitTime = w.waitTime;
        enemy.NextWaypoint = points[currentIndex].transform.position;
    }

    void OnDrawGizmos()
    {
        var wps = new List<Transform>();
        foreach (Transform c in transform)
            if (c.GetComponent<WayPointWithConnections>() != null) wps.Add(c);
        if (wps.Count == 0) return;

        Gizmos.color = Color.cyan;
        for (int i = 0; i < wps.Count; i++)
        {
            Gizmos.DrawSphere(wps[i].position, 0.12f);

            if (mode == Mode.Loop)
                Gizmos.DrawLine(wps[i].position, wps[(i + 1) % wps.Count].position);
            else if (i < wps.Count - 1)
                Gizmos.DrawLine(wps[i].position, wps[i + 1].position);
        }
    }
}