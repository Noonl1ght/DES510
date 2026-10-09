using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public GameObject route;       // Require route object containing waypoints
    public float speed = 2f;
    public float arriveThreshold = 0.1f;

    private int currentIndex;
    private float waitTimer = 0f;
    private bool isWaiting = false;
    private int direction = 1;      // 非 loop 时用于折返

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
