using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{

    public float speed = 2f;
    [Header("Used By Waypoints")]
    public Vector2 NextWaypoint;
    public float ViewDirection = 0f;
    public float WaitTime = 0f;
    public float RotateSpeed = 0f;
    public FOV_2 fov;


    private Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        NextWaypoint = transform.position;
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate() // FixedUpdate for physics-based movement
    {
        if (WaitTime >= 0)
        {
            WaitTime -= Time.fixedDeltaTime;
            return;
        }

        fov.ViewDirection = ViewDirection;
        fov.RotateSpeed = RotateSpeed;

        // Use Rigidbody2D for movement
        Vector2 newPos = Vector2.MoveTowards(
            rb.position, NextWaypoint, speed * Time.fixedDeltaTime);
        rb.MovePosition(newPos);
    }
}