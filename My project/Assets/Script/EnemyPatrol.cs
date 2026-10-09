using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{

    public float speed = 2f;
    [Header("Used By Waypoints")]
    public Vector2 NextWaypoint;
    public float WaitTime = 0f;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        NextWaypoint = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (WaitTime >= 0)
        { 
            WaitTime -= Time.deltaTime;
            return;
        }
        transform.position = Vector2.MoveTowards(
            transform.position, NextWaypoint, speed * Time.deltaTime);
    }
}
