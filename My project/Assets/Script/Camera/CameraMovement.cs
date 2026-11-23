using UnityEngine;
using System.Collections.Generic;

public class CameraMovement : MonoBehaviour
{
    [Header("Follow")]
    public Transform target;
    public Vector2 offset = Vector2.zero;
    public float smoothTime = 0.25f;

    [Header("Boundaries")]
    public Collider2D[] boundaries;
    private Collider2D[] verticalBoundaries;
    private Collider2D[] horizontalBoundaries;

    private Vector2 desired;
    private Vector2 velocity;
    private Camera cam;
    private float fixedZ;

    void Awake()
    {
        if (target == null)
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) target = player.transform;
        }
        cam = GetComponent<Camera>();
        fixedZ = transform.position.z;

        // init boundaries
        ClassifyBoundaries();
    }

    private void ClassifyBoundaries()
    {
        if (boundaries == null || boundaries.Length == 0)
        {
            verticalBoundaries = new Collider2D[0];
            horizontalBoundaries = new Collider2D[0];
            return;
        }

        List<Collider2D> vList = new List<Collider2D>();
        List<Collider2D> hList = new List<Collider2D>();

        foreach (var col in boundaries)
        {
            if (col == null) continue;
            Bounds b = col.bounds;

            if (b.size.y >= b.size.x) vList.Add(col);

            if (b.size.x >= b.size.y) hList.Add(col);
        }

        verticalBoundaries = vList.ToArray();
        horizontalBoundaries = hList.ToArray();
    }

    void FixedUpdate()
    {
        if (target == null) return;

        Vector2 playerPos = target.position;
        desired = playerPos + offset;

        float halfW = cam.orthographicSize * cam.aspect;
        float halfH = cam.orthographicSize;

        float minX = float.NegativeInfinity, maxX = float.PositiveInfinity;
        float minY = float.NegativeInfinity, maxY = float.PositiveInfinity;

        if (verticalBoundaries != null)
        {
            foreach (var col in verticalBoundaries)
            {
                if (col == null) continue;
                Bounds b = col.bounds;

                // 1. if player is in range
                bool playerInYRange = playerPos.y > b.min.y && playerPos.y < b.max.y;

                // 2. if camera is overlaping
                bool yOverlap = (transform.position.y + halfH > b.min.y) && (transform.position.y - halfH < b.max.y);

                if (playerInYRange && yOverlap) // if both condition met, adjust camera on this axis
                {
                    if (playerPos.x <= b.center.x)
                        maxX = Mathf.Min(maxX, b.min.x - halfW);
                    else
                        minX = Mathf.Max(minX, b.max.x + halfW);
                }
            }
        }

        if (horizontalBoundaries != null)
        {
            foreach (var col in horizontalBoundaries)
            {
                if (col == null) continue;
                Bounds b = col.bounds;

                // 1. if player is in range
                bool playerInXRange = playerPos.x > b.min.x && playerPos.x < b.max.x;

                // 2. if camera is overlaping
                bool xOverlap = (transform.position.x + halfW > b.min.x) && (transform.position.x - halfW < b.max.x);

                if (playerInXRange && xOverlap) // if both condition met, adjust camera on this axis
                {
                    if (playerPos.y <= b.center.y)
                        maxY = Mathf.Min(maxY, b.min.y - halfH);
                    else
                        minY = Mathf.Max(minY, b.max.y + halfH);
                }
            }
        }

        // apply
        desired.x = Mathf.Clamp(desired.x, minX, maxX);
        desired.y = Mathf.Clamp(desired.y, minY, maxY);

        // smooth
        Vector2 smoothed = Vector2.SmoothDamp(transform.position, desired, ref velocity, smoothTime);
        transform.position = new Vector3(smoothed.x, smoothed.y, fixedZ);
    }
}