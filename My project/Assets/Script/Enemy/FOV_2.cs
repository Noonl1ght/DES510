using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;
[RequireComponent(typeof(LineRenderer))]

public class FOV_2 : MonoBehaviour
{
    [Header("Layers")]
    public LayerMask targetlayer;
    public LayerMask wallLayers;

    public GameObject playerRef;


    [Header("FOV Vars")]
    public float radius = 5f;
    [Range(1, 360)] public float angle = 45f;          // sight angle
    [Range(0, 360)] public float ViewDirection = 0f;   // sight direction（0 = upward）
    public float RotateSpeed = 0f;// rotation speed
    [Range(0, 360)] public float ViewDirectionCurrent = 0f;
    public float edgeSoftness = 0.1f;// 0 = hard edge, 1 = soft edge

    [Header("Renderer")]
    public int segments = 30;                          // curve segments
    public Color fovColor = new Color(1f, 1f, 0f, 0.6f);
    public float lineWidth = 0.05f;
    public bool CanSeePlayer { get; private set; }
    private LineRenderer lr;
    [SerializeField] private Light2D viewLight;   //2D light for the FOV

    [Header("Sprite")]
    [SerializeField] private Sprite upSprite;
    [SerializeField] private Sprite downSprite;
    [SerializeField] private Sprite rightSprite;
    [SerializeField] private Sprite leftSprite;
    [SerializeField] private SpriteRenderer SpriteRenderer;
    [Header("Origin")]
    public Collider2D Origin;//shadow origin, used to get the origin position for the FOV
    private Vector2 OriginPosition;

    private void Awake()
    {
        ViewDirectionCurrent = ViewDirection;
        playerRef = GameObject.FindGameObjectWithTag("Player");

        if (Origin != null)
            OriginPosition = Origin.bounds.center;
        else
            Debug.LogError($"{name}: Origin collider not assigned!", this);
    }

    void Start()
    {
        playerRef = GameObject.FindGameObjectWithTag("Player");

        // initialize LineRenderer
        lr = GetComponent<LineRenderer>();
        lr.useWorldSpace = false;                   // local location
        lr.loop = false;
        lr.startWidth = lineWidth;
        lr.endWidth = lineWidth;
        lr.startColor = fovColor;
        lr.endColor = fovColor;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.sortingOrder = 99;

        //var s = Resources.Load<Sprite>("Sprites/enemy1_sprite_1_up");
        //Debug.Log(s == null ? "❌ unable to load" : "✅ loaded: " + s.name);

        StartCoroutine(FOVCheck());
    }

    private Vector2 GetViewDirection()
    {
        float rad = ViewDirectionCurrent * Mathf.Deg2Rad;
        return new Vector2(Mathf.Sin(rad), Mathf.Cos(rad));
    }
    //=====================================
    private void Update()
    {
        UpdateViewDirection();
        DrawFOV();
        UpdateSprite();
    }

    private void UpdateViewDirection()
    {
        // Smoothly rotate the view direction towards the target angle
        ViewDirectionCurrent = Mathf.MoveTowardsAngle(
            ViewDirectionCurrent,
            ViewDirection,
            RotateSpeed * Time.deltaTime
        );
    }

    private void DrawFOV()
    {
        // corner points count = segments + 2 (origin + segments + back to origin)
        int pointCount = segments + 2;
        lr.positionCount = pointCount;

        float startAngle = -angle / 2;
        float step = angle / (segments - 1);
        Vector2 baseDir = GetViewDirection();

        // origin point
        lr.SetPosition(0, Vector2.zero);

        // curve points
        for (int i = 0; i < segments; i++)
        {
            float a = startAngle + step * i;
            Vector2 dir = Quaternion.Euler(0, 0, -a) * (Vector2)baseDir;
            lr.SetPosition(i + 1, dir * radius);
        }

        // back to origin
        lr.SetPosition(pointCount - 1, Vector2.zero);

        if (viewLight == null) return;

        // light radius
        viewLight.pointLightOuterRadius = radius * (1f + edgeSoftness);
        viewLight.pointLightInnerRadius = radius;

        // light angle
        viewLight.pointLightOuterAngle = angle * (1f + edgeSoftness);
        viewLight.pointLightInnerAngle = angle;

        // light rotation
        viewLight.transform.localRotation = Quaternion.Euler(0f, 0f, -ViewDirectionCurrent);
    }

    private void UpdateSprite()
    {
        SpriteRenderer sr = SpriteRenderer;
        Sprite sprite = ViewDirectionCurrent switch //switch sprite based on current view direction
        {
            < 45f or >= 315f => upSprite,
            >= 45f and < 135f => rightSprite,
            >= 135f and < 225f => downSprite,
            _ => leftSprite,
        };
        sr.sprite = sprite;
    }
    //=====================================
    private IEnumerator FOVCheck()
    {
        WaitForSeconds wait = new WaitForSeconds(0.2f);

        while (true)
        {
            yield return wait;
            fieldOfView();
        }
    }

    private void fieldOfView()
    {
        /*Collider2D[] rangeCheck = Physics2D.OverlapCircleAll(transform.position, radius, targetlayer);//check if player is in range
        
        //++++
        Debug.Log($"detected {rangeCheck.Length} targets");
        //++++
        
        if (rangeCheck.Length > 0)
        {
            Transform target = rangeCheck[0].transform;

            // identify direction to target
            Vector2 directionToTarget = (target.position - transform.position).normalized;

            // identify view direction
            Vector2 viewDir = GetViewDirection();

            //++++
            float angleToTarget = Vector2.Angle(viewDir, directionToTarget);
            Debug.Log($"target angle difference = {angleToTarget}, threshold = {angle / 2}");
            //++++
            

            //check if the target is within the field of view angle
            if (Vector2.Angle(viewDir, directionToTarget) < angle / 2)
                {
                    float distanceToTarget = Vector2.Distance(transform.position, target.position);

                    //++++
                    RaycastHit2D hit = Physics2D.Raycast(transform.position, directionToTarget, distanceToTarget, wallLayers);

                    if (hit.collider != null)
                        Debug.Log($"ray hit: {hit.collider.name}, Layer: {LayerMask.LayerToName(hit.collider.gameObject.layer)}");
                    else
                        Debug.Log("ray not blocked");
                    //++++


                if (!Physics2D.Raycast(transform.position, directionToTarget, distanceToTarget, wallLayers))
                {
                    CanSeePlayer = true;
                    //++++
                    Debug.Log($"CanSeePlayer = true");
                    //++++
                }

                    else
                        CanSeePlayer = false;
                }
            else
            {
                CanSeePlayer = false;
            }
        }
        else
        {
            CanSeePlayer = false;
        }*/
        CanSeePlayer = false;//reset to false, if all checks pass, it will be set to true

        if (playerRef == null)
        {
            playerRef = GameObject.FindGameObjectWithTag("Player");
            if (playerRef == null) return;
        }

        if (Origin != null)
            OriginPosition = Origin.bounds.center;// update origin position in case the origin object moves
        else
            Debug.LogError($"{name}: Origin collider not assigned!", this);
        Vector2 origin = OriginPosition;
        Vector2 toPlayer = (Vector2)playerRef.transform.position - origin;

        // 1. distance
        float sqrDist = toPlayer.sqrMagnitude;      // use sqrMagnitude to avoid sqrt calculation
        if (sqrDist > radius * radius) 
            {
            //Debug.Log($"player is too far away, sqrdist = {sqrDist}, radius = {radius}");
            return; 
            }     //dist > radius
        float dist = Mathf.Sqrt(sqrDist);

        // 2. angle
        Vector2 viewDir = GetViewDirection();
        float angleToTarget = Vector2.Angle(viewDir, toPlayer.normalized);
        if (angleToTarget > angle / 2f) return;

        // 3. block
        RaycastHit2D hit = Physics2D.Raycast(origin, toPlayer.normalized, dist, wallLayers);
        if (hit.collider != null)
        {
            // blocked
            Debug.Log($"ray hit: {hit.collider.name}, Layer: {LayerMask.LayerToName(hit.collider.gameObject.layer)}");
            return;
        }

        CanSeePlayer = true; // all checks passed, can see player
        Debug.Log("CAN SEE PLAYER");
    }
    // draw field
    private void OnDrawGizmosSelected()
    {
        Vector2 pos = transform.position;
        Vector2 viewDir = GetViewDirection();

        Vector2 leftDir = Quaternion.Euler(0, 0, angle / 2) * (Vector2)viewDir;
        Vector2 rightDir = Quaternion.Euler(0, 0, -angle / 2) * (Vector2)viewDir;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(pos, pos + (Vector2)viewDir * radius);
        Gizmos.color = Color.red;
        Gizmos.DrawLine(pos, pos + leftDir * radius);
        Gizmos.DrawLine(pos, pos + rightDir * radius);
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(pos, radius);
    }
}