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
    public Collider2D[] CollidersOnMap; // obstacle colliders that will be used for pathfinding
    public Collider2D[] SelfCollider; //collider used to calculate the route points with colliders on the map
    public BoxCollider2D MaxRange;// the maximum range of the pathfinding, the enemy will not go outside this box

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
    private List<List<int>> VisibilityGraph = new();

    #region // Pathfinding Map Building
    private void Awake() // Once awake, build the visibility graph, inflate the obstacles by the enemy's collider radius
    {
        List<Vector2[]> obstaclePolygons = new();
        AgentRadius = GetAgentRadius();
        foreach (var col in CollidersOnMap)
        {
            if (col == null) continue;

            Vector2[] poly = null;
            if (col is BoxCollider2D box)
                poly = BoxToPolygon(box);
            //else if (col is PolygonCollider2D polyCol)
                
            if (poly == null) continue;

            Vector2[] inflated = InflateRect(poly, AgentRadius);
            InflatedPolygons.Add(inflated);
            ObstacleVerts.AddRange(inflated);
        }
        BuildObstacleEdges();
        BuildVisibilityGraph();
    }

    Vector2[] BoxToPolygon(BoxCollider2D box)//get the 4 corners of the box collider in world coordinates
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

    float GetAgentRadius()//get the maximum radius of the enemy's colliders, used to inflate the obstacles
    {
        float r = 0f;
        foreach (var c in SelfCollider)
        {
            if (c == null) continue;
            var b = c.bounds;
            r = Mathf.Max(r, Mathf.Max(b.extents.x, b.extents.y));
        }
        return r;
    }

    Vector2[] InflateRect(Vector2[] rect, float radius)//inflate the rectangle by enemy collider radius, return the 4 corners of the inflated rectangle in counter-clockwise order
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
    void BuildObstacleEdges()//build the edges of the inflated obstacles, used for detecting if the path intersects with the obstacles, and for pathfinding
    {
        ObstacleEdges.Clear();
        foreach (var poly in InflatedPolygons)
        {
            int n = poly.Length;
            for (int i = 0; i < n; i++)
                ObstacleEdges.Add((poly[i], poly[(i + 1) % n]));
        }
    }

    void BuildVisibilityGraph()
    {
        VisibilityGraph.Clear();

        int polyCount = InflatedPolygons.Count;

        // level 1: each vertex of each polygon is a node in the graph
        // 需要全局索引 → 用 (pi, vi) 二元组做 key，或直接给每个顶点分配全局 id
        // 这里用 Dictionary<(int,int), List<(int,int)>> 最直观
        var graph = new Dictionary<(int poly, int vert), List<(int, int)>>();

        for (int pi = 0; pi < polyCount; pi++)
            for (int vi = 0; vi < InflatedPolygons[pi].Length; vi++)
                graph[(pi, vi)] = new List<(int, int)>();

        // 第二层：只在不同多边形之间配对
        for (int pi = 0; pi < polyCount; pi++)
        {
            for (int pj = pi + 1; pj < polyCount; pj++) // pj 从 pi+1 开始，天然跳过同组
            {
                var polyA = InflatedPolygons[pi];
                var polyB = InflatedPolygons[pj];

                for (int vi = 0; vi < polyA.Length; vi++)
                {
                    for (int vj = 0; vj < polyB.Length; vj++)
                    {
                        if (SegmentClear(polyA[vi], polyB[vj]))
                        {
                            graph[(pi, vi)].Add((pj, vj));
                            graph[(pj, vj)].Add((pi, vi));
                        }
                    }
                }
            }
        }

        VisibilityGraph = graph; // 或转成更适合 A* 的结构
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



}