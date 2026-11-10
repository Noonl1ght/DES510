using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using System;
public class EnemyPathFindingRoute : MonoBehaviour
{
    public EnemyPatrol enemy;
    public Transform target;//player
    public GameObject route; // disable when triggered chasing

    [Header("Colliders")]
    //public Collider2D[] CollidersOnMap; // obstacle colliders that will be used for pathfinding
    public GameObject[] CollidersOnMapRoots; // root objects that contain the obstacle colliders, used to expand the colliders on map
    public Collider2D SelfCollider; //collider used to calculate the route points with colliders on the map
    //public BoxCollider2D MaxRange;// the maximum range of the pathfinding, the enemy will not go outside this box. using colliders on map currently 

    public float ReplanInterval = 0.2f;
    public float ArriveThreshold = 0.15f;
    public float RotateSpeed = 100;
    //public float MinTargetDistance = 0.5f;

    private Queue<Vector2> pathQueue = new();
    private float ReplanTimer;
    private bool Initialized;
    private float AgentRadius;
    private List<Vector2[]> InflatedPolygons = new();
    private List<Vector2> ObstacleVerts = new();
    private List<(Vector2 a, Vector2 b)> ObstacleEdges = new();
    private Dictionary<(int poly, int vert), List<(int poly, int vert)>> VisibilityGraph = new();

    #region // Pathfinding Map Building
    // Once awake: collect obstacle colliders, inflate them by the enemy radius, build obstacle edges, and build the visibility graph.
    private void Awake()
    {
        List<Vector2[]> obstaclePolygons = new();
        AgentRadius = GetAgentRadius();
        InflateCollidersOnMap();
        BuildObstacleEdges();
        //CleanInternalVerticesNEdges();//included in "build visibility graph ()"
        BuildVisibilityGraph();
    }

    //inflate the colliders
    void InflateCollidersOnMap()
    {
        foreach (var root in CollidersOnMapRoots)
        {
            if (root == null) continue;

            foreach (var col in root.GetComponentsInChildren<Collider2D>())
            {
                if (col == null) continue;

                Vector2[] poly = null;
                if (col is BoxCollider2D box)
                    poly = BoxToPolygon(box);
                // else if (col is PolygonCollider2D polyCol) { add here if support PolygonCollider2D }

                if (poly == null) continue;

                Vector2[] inflated = InflateRect(poly, AgentRadius);
                InflatedPolygons.Add(inflated);
                ObstacleVerts.AddRange(inflated);
            }
        }
    }

    Vector2[] BoxToPolygon(BoxCollider2D box)// get the 4 corners in world coords, counter-clockwise
    {
        Bounds b = box.bounds;
        Vector2 min = b.min;
        Vector2 max = b.max;
        return new[]
        {
        new Vector2(min.x, min.y),
        new Vector2(max.x, min.y),
        new Vector2(max.x, max.y),
        new Vector2(min.x, max.y),
        };
    }

    float GetAgentRadius()// get the enemy's circle collider radius, used to inflate the obstacles
    {
        if (SelfCollider == null) return 0f;

        if (SelfCollider is CircleCollider2D circle)
            return circle.radius * Mathf.Max(
                Mathf.Abs(circle.transform.lossyScale.x),
                Mathf.Abs(circle.transform.lossyScale.y));

        Debug.LogWarning("SelfCollider is not a CircleCollider2D, falling back to bounds");
        var b = SelfCollider.bounds;
        return Mathf.Max(b.extents.x, b.extents.y);
    }

    //inflate the rectangle by enemy collider radius, return the 4 corners of the inflated rectangle in counter-clockwise order
    Vector2[] InflateRect(Vector2[] rect, float radius)
        {
            // rect: [min, (max.x,min.y), max, (min.x,max.y)]
            Vector2 min = rect[0];
            Vector2 max = rect[2];
            min -= new Vector2(radius, radius);
            max += new Vector2(radius, radius);
            return new[]
            {
            new Vector2(min.x, min.y),
            new Vector2(max.x, min.y),
            new Vector2(max.x, max.y),
            new Vector2(min.x, max.y),
        };
    }
    
    //build the edges of the inflated obstacles, used for visibility graph detecting if the path intersects with the obstacles
    void BuildObstacleEdges()
    {
        ObstacleEdges.Clear();
        foreach (var poly in InflatedPolygons)
        {
            int n = poly.Length;
            for (int i = 0; i < n; i++)
                ObstacleEdges.Add((poly[i], poly[(i + 1) % n]));
        }
    }

    // general point-in-polygon test using ray-casting algorithm
    bool IsPointInPolygon(Vector2 p, Vector2[] poly)
    {
        bool inside = false;
        int n = poly.Length;
        for (int i = 0, j = n - 1; i < n; j = i++)
        {
            Vector2 a = poly[i];
            Vector2 b = poly[j];
            // ray crossing 
            if (((a.y > p.y) != (b.y > p.y)) &&
                (p.x < (b.x - a.x) * (p.y - a.y) / (b.y - a.y) + a.x))
            {
                inside = !inside;
            }
        }
        return inside;
    }

    void BuildVisibilityGraph()
    {
        VisibilityGraph.Clear();
        VisibilityGraph = new Dictionary<(int poly, int vert), List<(int poly, int vert)>>();

        int polyCount = InflatedPolygons.Count;

        // HashSet to record internal verts (polyIndex, vertIndex)
        HashSet<(int, int)> hiddenVerts = new HashSet<(int, int)>();

        //Step 0 : record internal vertices to exclude
        // ================= Step1: overlaping edge detection + step2：ray detection =================
        for (int pi = 0; pi < polyCount; pi++)
        {
            for (int pj = pi + 1; pj < polyCount; pj++)
            {
                var polyA = InflatedPolygons[pi];
                var polyB = InflatedPolygons[pj];
                bool overlap = false;

                // if any edge is overlaping the polygon has vertice in other polygon
                for (int i = 0; i < polyA.Length && !overlap; i++)
                {
                    for (int j = 0; j < polyB.Length && !overlap; j++)
                    {
                        if (SegmentsIntersectStrict(polyA[i], polyA[(i + 1) % polyA.Length],
                                                    polyB[j], polyB[(j + 1) % polyB.Length]))
                        {
                            overlap = true;
                        }
                    }
                }

                // if overlap search for the internal vertice
                if (overlap)
                {
                    foreach (var vi in polyA) 
                        if (IsPointInPolygon(vi, polyB)) hiddenVerts.Add((pi, System.Array.IndexOf(polyA, vi)));
                    foreach (var vj in polyB) 
                        if (IsPointInPolygon(vj, polyA)) hiddenVerts.Add((pj, System.Array.IndexOf(polyB, vj)));
                }
            }
        }

        // step 1 : initialize the visibility graph with empty adjacency lists (with out internal vertices)
        for (int pi = 0; pi < polyCount; pi++)
        {
            for (int vi = 0; vi < InflatedPolygons[pi].Length; vi++)
            {
                if (!hiddenVerts.Contains((pi, vi)))
                {
                    VisibilityGraph[(pi, vi)] = new List<(int, int)>();
                }
            }
        }

        // step 2 : connect vertices in adjacency lists

        // same polygon: connect consecutive vertices. Non-adjacent vertices of the same polygon are never connected
        for (int pi = 0; pi < polyCount; pi++)
        {
            int n = InflatedPolygons[pi].Length;
            for (int vi = 0; vi < n; vi++)
            {
                int vj = (vi + 1) % n;
                if (VisibilityGraph.ContainsKey((pi,vi))&& VisibilityGraph.ContainsKey((pi, vj)))
                AddUndirectedEdge((pi, vi), (pi, (vi + 1) % n));

            }
        }

        // different polygon: visibility detection
        for (int pi = 0; pi < polyCount; pi++)
        {
            for (int pj = pi + 1; pj < polyCount; pj++)
            {
                var polyA = InflatedPolygons[pi];
                var polyB = InflatedPolygons[pj];

                for (int vi = 0; vi < polyA.Length; vi++)// for each vertex in polyA
                {
                    if (!VisibilityGraph.ContainsKey((pi, vi))) continue;

                    for (int vj = 0; vj < polyB.Length; vj++)// for each vertex in polyB
                    {
                        if (!VisibilityGraph.ContainsKey((pj, vj))) continue;

                        if (SegmentClear(polyA[vi], polyB[vj])) // if the segment between two vertices does not intersect any obstacle edges, add them to each other's adjacency list
                        {
                            AddUndirectedEdge((pi, vi), (pj, vj));//add the reverse edge as well, since the graph is undirected
                        }
                    }
                }
            }
        }
    }

    bool SegmentClear(Vector2 a, Vector2 b)
    {
        foreach (var (c, d) in ObstacleEdges)// check if the segment ab intersects any obstacle edge cd
        {
            if (SegmentsIntersectStrict(a, b, c, d))
                return false;
        }

        return true;
    }

    bool SegmentsIntersectStrict(Vector2 p1, Vector2 p2, Vector2 q1, Vector2 q2)// check if the segments p1p2 and q1q2 intersect strictly
    {
        float d1 = Cross(q2 - q1, p1 - q1);
        float d2 = Cross(q2 - q1, p2 - q1);
        float d3 = Cross(p2 - p1, q1 - p1);
        float d4 = Cross(p2 - p1, q2 - p1);

        return ((d1 > 0f && d2 < 0f) || (d1 < 0f && d2 > 0f)) &&
               ((d3 > 0f && d4 < 0f) || (d3 < 0f && d4 > 0f));
    }

    float Cross(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;

    void AddUndirectedEdge((int poly, int vert) a, (int poly, int vert) b)// add an undirected edge for both vertices once detection passed in the visibility graph
    {
        VisibilityGraph[a].Add(b);
        VisibilityGraph[b].Add(a);
    }

    #endregion // Pathfinding Map Building End


    void OnEnable() 
    {
        route.SetActive(false); ;
    
    }
    void Start() 
    { 
        this.enabled = false; // unable this script by default, enable it when needed, and automatically disable EnemyRoute script on the same object to avoid conflict.
    }

    void Update()
    {
        if (enemy == null || target == null) return;
        if (!Initialized) { Replan(); Initialized = true; }

        if (Vector2.Distance(enemy.transform.position, enemy.NextWaypoint) < ArriveThreshold)
            AdvancePath();

        ReplanTimer -= Time.deltaTime;
        if (ReplanTimer <= 0f) 
        {
            Replan(); ReplanTimer = ReplanInterval; 
        }

        enemy.WaitTime = -1f;//no wait time when chasing
        enemy.RotateSpeed = RotateSpeed;
        enemy.ViewDirection = AngleTo(target.position);
    }

    void Replan() 
    {
        /* 查询路径 → 填队列 → 若当前段可保留则保留 */ 
    }
    void AdvancePath() 
    {
        /* 出队或重规划 */ 
    }
    float AngleTo(Vector2 p) 
    { 
        return Mathf.Atan2(p.y - enemy.transform.position.y, p.x - enemy.transform.position.x) * Mathf.Rad2Deg;
    }


    void OnDrawGizmosSelected() //visual debug for visibility graph
    {
        // 1. inflated polygons (cyan)
        Gizmos.color = Color.cyan;
        foreach (var poly in InflatedPolygons)
        {
            if (poly == null || poly.Length < 2) continue;
            int n = poly.Length;
            for (int i = 0; i < n; i++)
                Gizmos.DrawLine(poly[i], poly[(i + 1) % n]);
        }

        // 2. obstacle edges (yellow, coincides with the outline, but drawn separately to verify ObstacleEdges)
        Gizmos.color = Color.yellow;
        foreach (var (a, b) in ObstacleEdges)
            Gizmos.DrawLine(a, b);

        // 3. edges of the visibility graph (red, semi-transparent for a thin line effect)
        Gizmos.color = new Color(1f, 0f, 0f, 0.5f);
        foreach (var kv in VisibilityGraph)
        {
            var (pi, vi) = kv.Key;
            Vector2 from = InflatedPolygons[pi][vi];
            foreach (var (pj, vj) in kv.Value)
            {
                Vector2 to = InflatedPolygons[pj][vj];
                Gizmos.DrawLine(from, to);
            }
        }

        // 4. vertices (white spheres)
        Gizmos.color = Color.white;
        foreach (var poly in InflatedPolygons)
            foreach (var v in poly)
                Gizmos.DrawSphere(v, 0.08f);
    }
}