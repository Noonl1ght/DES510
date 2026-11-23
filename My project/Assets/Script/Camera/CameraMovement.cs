using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [Header("Follow")]
    public Transform target;
    public Vector2 offset = Vector2.zero;
    public float smoothTime = 0.25f;

    [Header("Boundaries")]
    public Collider2D[] boundaries;

    [Header("Out Of View")]
    public float tolerence = 0.5f;

    private Vector2 velocity;
    private Camera cam;
    private float fixedZ;

    void Awake()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;
        cam = GetComponent<Camera>();
        fixedZ = transform.position.z;
    }

    void LateUpdate()
    {
        if (target == null) return;

        // 1. target follow point = target + offset
        Vector2 followTarget = (Vector2)target.position + offset;

        // 2. target out of view? (tolerence)
        bool outOfView = IsOutOfView(followTarget);

        // 3. push out of boundaries, get final target
        Vector2 finalTarget;
        if (outOfView)
        {
            // cross
            finalTarget = followTarget;
        }
        else
        {
            // clamp
            finalTarget = GetClampedPosition(followTarget);
        }

        // 4. final smooth damp
        Vector2 current = transform.position;
        Vector2 smoothed = Vector2.SmoothDamp(current, finalTarget, ref velocity, smoothTime);

        transform.position = new Vector3(smoothed.x, smoothed.y, fixedZ);
    }

    private bool IsOutOfView(Vector2 followTarget)
    {
        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;
        Vector2 camPos = transform.position;

        return followTarget.x < camPos.x - halfW - tolerence
            || followTarget.x > camPos.x + halfW + tolerence
            || followTarget.y < camPos.y - halfH - tolerence
            || followTarget.y > camPos.y + halfH + tolerence;
    }

    /*    private Vector2 PushOutOfBoundaries(Vector2 pos)
        {
            if (boundaries == null || boundaries.Length == 0) return pos;

            float halfH = cam.orthographicSize;
            float halfW = halfH * cam.aspect;

            foreach (var col in boundaries)
            {
                if (col == null) continue;

                Bounds b = col.bounds;

                float camMinX = pos.x - halfW, camMaxX = pos.x + halfW;
                float camMinY = pos.y - halfH, camMaxY = pos.y + halfH;

                // not intersecting, skip
                if (camMaxX <= b.min.x || camMinX >= b.max.x ||
                    camMaxY <= b.min.y || camMinY >= b.max.y)
                    continue;

                // minimum penetration direction, push fully (damping handled by final SmoothDamp)
                float pushLeft = b.min.x - camMaxX;
                float pushRight = b.max.x - camMinX;
                float pushDown = b.min.y - camMaxY;
                float pushUp = b.max.y - camMinY;

                float minPush = Mathf.Min(
                    Mathf.Abs(pushLeft), Mathf.Abs(pushRight),
                    Mathf.Abs(pushDown), Mathf.Abs(pushUp));

                if (minPush == Mathf.Abs(pushLeft)) pos.x += pushLeft;
                else if (minPush == Mathf.Abs(pushRight)) pos.x += pushRight;
                else if (minPush == Mathf.Abs(pushDown)) pos.y += pushDown;
                else pos.y += pushUp;
            }

            return pos;
        }*/

    private Vector2 GetClampedPosition(Vector2 desiredPos)
    {
        if (boundaries == null || boundaries.Length == 0) return desiredPos;

        float halfH = cam.orthographicSize;
        float halfW = halfH * cam.aspect;

        // find all boundaries
        foreach (var col in boundaries)
        {
            if (col == null) continue;
            Bounds b = col.bounds;

            // ==========================================
            // 1. X-Axis
            // if camera contacting the boundary from X-Axis
            // ==========================================
            bool yOverlap = (desiredPos.y + halfH > b.min.y) && (desiredPos.y - halfH < b.max.y);

            if (yOverlap)
            {
                // contacting from right
                if (desiredPos.x - halfW < b.max.x && desiredPos.x > b.center.x)
                {
                    desiredPos.x = b.max.x + halfW; // lock to right
                }
                // contacting from left
                else if (desiredPos.x + halfW > b.min.x && desiredPos.x < b.center.x)
                {
                    desiredPos.x = b.min.x - halfW; // lock to left
                }
            }

            // ==========================================
            // 2. Y-Axis
            // if camera contacting the boundary from Y-Axis
            // ==========================================
            bool xOverlap = (desiredPos.x + halfW > b.min.x) && (desiredPos.x - halfW < b.max.x);

            if (xOverlap)
            {
                // contacting from above
                if (desiredPos.y - halfH < b.max.y && desiredPos.y > b.center.y)
                {
                    desiredPos.y = b.max.y + halfH; // lock to above
                }
                // contacting from below
                else if (desiredPos.y + halfH > b.min.y && desiredPos.y < b.center.y)
                {
                    desiredPos.y = b.min.y - halfH; // lock to below
                }
            }
        }
        return desiredPos;
    }
}