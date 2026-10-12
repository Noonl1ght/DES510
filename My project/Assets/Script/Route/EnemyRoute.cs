using System.Collections.Generic;
using UnityEngine;

public class EnemyRoute : MonoBehaviour
{
    public enum Mode { Loop, PingPong } // mode of current route
    public Mode mode = Mode.Loop;

    public EnemyPatrol enemy;


    private List<WayPointWithConnections> points = new();
    private int targetpoint = 0; // the target position of the enemy
    private int dir = 1;

    void Awake()
    {
        foreach (var waypoint in GetComponentsInChildren<WayPointWithConnections>())// get all WayPointWithConnections components in children
        {
            {
                points.Add(waypoint); // add the component to the list of waypoints. ==ODER IN LIST RELIES ON THE ORDER OF THE CHILDREN IN THE HIERARCHY==
                waypoint.Init(this); // this = parent EnemyRoute, initialize the waypoint with this route
            }
        }
    }
    void Start()
    {
        if (enemy == null || points.Count == 0) //no enemy set to this route or no waypoints
        {
            Debug.LogError($"{name}: no enemy or no waypoint");
            enabled = false;
            return;
        }

        enemy.transform.position = points[0].transform.position; // move enemy to the first waypoint
        enemy.WaitTime = points[0].waitTime; //set enemy variable - wait time
        enemy.NextWaypoint = points[targetpoint].transform.position; //set enemy variable - next waypoint
    }

    public void OnReach(WayPointWithConnections wp) //wp is the waypoint that the enemy has reached, this function is called by the waypoint when the enemy reaches it
    {
        int n = points.Count;

        if (mode == Mode.Loop)
        {
            targetpoint = (targetpoint + 1) % n;
        }
        else
        {
            int next = targetpoint + dir;
            if (next < 0 || next >= n)
            {
                dir = -dir;
                next = targetpoint + dir;
            }
            targetpoint = next;
        }

        Debug.Log($"{name}: Enemy reached waypoint {wp.name}, next target is {points[targetpoint].name}");

        //set enemy variables
        enemy.WaitTime = wp.waitTime; //waiting time of current wp
        enemy.ViewDirection = (dir == 1)? wp.ViewDirection1 : wp.ViewDirection2; //set view angle of current wp based on the direction of enemy movement
        enemy.RotateSpeed = wp.rotateSpeed; //set rotation speed of current wp
        enemy.NextWaypoint = points[targetpoint].transform.position;//position of next wp
    }

    void OnDrawGizmos() // draw the route in the scene view
    {
            var wps = new List<WayPointWithConnections>();
            foreach (Transform c in transform)
                if (c.TryGetComponent<WayPointWithConnections>(out var wp)) wps.Add(wp);
            if (wps.Count == 0) return;

            Gizmos.color = Color.cyan;
            for (int i = 0; i < wps.Count; i++)
            {
                //draw position
                Vector2 p = wps[i].transform.position;
                Gizmos.DrawSphere(p, 0.12f);

                //draw view direction1
                float rad1 = wps[i].ViewDirection1 * Mathf.Deg2Rad;
                Vector2 dir1 = new Vector3(Mathf.Sin(rad1), Mathf.Cos(rad1), 0f);
                Vector2 end1 = p + dir1 * 1f;

                Gizmos.color = Color.red;
                Gizmos.DrawLine(p, end1);
                Gizmos.DrawSphere(end1, 0.06f);
                Gizmos.color = Color.cyan;

                //draw view direction2
                float rad2 = wps[i].ViewDirection2 * Mathf.Deg2Rad;
                Vector2 dir2 = new Vector3(Mathf.Sin(rad2), Mathf.Cos(rad2), 0f);
                Vector2 end2 = p + dir2 * 1f;

                Gizmos.color = Color.yellow;
                Gizmos.DrawLine(p, end2);
                Gizmos.DrawSphere(end2, 0.06f);
                Gizmos.color = Color.cyan;

            //draw route
            Vector2 next = wps[(i + 1) % wps.Count].transform.position;
                if (mode == Mode.Loop)
                    Gizmos.DrawLine(p, next);
                else if (i < wps.Count - 1)
                    Gizmos.DrawLine(p, wps[i + 1].transform.position);
            }
        }

}