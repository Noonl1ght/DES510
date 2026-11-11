using UnityEngine;

public class EnemyPatrolChase : MonoBehaviour
{

    public float speed = 2f;
    [Header("Used By Waypoints")]
    public Vector2 NextWaypoint;
    public float ViewDirection = 0f;
    public float WaitTime = 0f;
    public float RotateSpeed = 0f;
    public FOV_2 fov;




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
        fov.ViewDirection = ViewDirection;
        fov.RotateSpeed = RotateSpeed;
        transform.position = Vector2.MoveTowards(
            transform.position, NextWaypoint, speed * Time.deltaTime);
    }
}
