using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.LowLevel;
using System;
public class EnemyPathFindingRoute : MonoBehaviour
{
    public EnemyPatrol enemy;
    [SerializeField]private Transform target;//player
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
    private bool HasTriggeredInactive = false;
    private Transform targetclear;// if the target is inside the inflated obstacles, use a shadow target outside the obstacles to chase
    [SerializeField] private float TargetPushEpsilon = 0.1f; // the distance to push the target outside the inflated obstacles
    // get center of SelfCollider to later calculate enemy center offset and detect enemy's next waypoint arrival
    Vector2 GetEnemyCenter()
    {
        if (SelfCollider != null)
            return SelfCollider.bounds.center;
        return enemy.transform.position;
    }

    #region // Pathfinding Map Building
    // Once awake: collect obstacle colliders, inflate them by the enemy radius, build obstacle edges, and build the visibility graph.
    private void Awake()
    {
        target = GameObject.FindGameObjectWithTag("Player")?.transform;
        var shadow = new GameObject("TargetClearShadow");
        targetclear = shadow.transform;
        List<Vector2[]> obstaclePolygons = new();
        AgentRadius = GetAgentRadius();
        InflateCollidersOnMap();
        BuildObstacleEdges();
        //CleanInternalVerticesNEdges();//included in "build visibility graph ()"
        BuildVisibilityGraph();
        if (!HasTriggeredInactive)
        {
            this.enabled = false;
            HasTriggeredInactive = true;
        }// unable this script by default once, enable it when needed, and automatically disable EnemyRoute script on the same object to avoid conflict.
        //this happens after vilibility graph is built in Awake, so the pathfinding can be used immediately once enabled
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
                if (VisibilityGraph.ContainsKey((pi, vi)) && VisibilityGraph.ContainsKey((pi, vj)))
                {
                    if (SegmentClear(InflatedPolygons[pi][vi], InflatedPolygons[pi][vj]))// if the edge between two consecutive vertices does not intersect any other obstacle edges
                        AddUndirectedEdge((pi, vi), (pi, (vi + 1) % n));
                }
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
        // unable this script by default, enable it when needed, and automatically disable EnemyRoute script on the same object to avoid conflict.
        //this happens after vilibility graph is built in Awake, so the pathfinding can be used immediately when enabled
    }

    void Update()
    {
        if (enemy == null || target == null) return;
        if (!Initialized) { Replan(); Initialized = true; }

        if (Vector2.Distance(GetEnemyCenter(), enemy.NextWaypoint) < ArriveThreshold)//reach the next waypoint, advance to the next one
            AdvancePath();

        ReplanTimer -= Time.deltaTime;
        if (ReplanTimer <= 0f) 
        {
            Replan(); ReplanTimer = ReplanInterval; 
        }

        enemy.WaitTime = -1f;//no wait time when chasing
        enemy.RotateSpeed = RotateSpeed;
        enemy.ViewDirection = AngleTo(enemy.NextWaypoint);
    }

    #region // Pathfinding
    void Replan() 
    {
        UpdateTargetClear();//get the targetclear position, if the target is inside the inflated obstacles, use a shadow target outside the obstacles to chase

        Vector2 startPos = GetEnemyCenter();
        Vector2 targetPos = targetclear.position;
        //Debug.Log($"[Replan] startInside={IsPointInAnyInflated(startPos)} targetInside={IsPointInAnyInflated(targetPos)}");

        if (SegmentClear(startPos, targetPos))// can directly see the target, directly chase target
        {
            SetPath(new List<Vector2> { startPos, targetPos });
            //Debug.Log("can direct see player");

        }
        else // can't directly see the target, need to find a path through the visibility graph
        {
            List<(int poly, int vert)> startNeighbors = new();
            List<(int poly, int vert)> targetNeighbors = new();
            //======start target pos debug======
            int visStart = 0, visTarget = 0;
            foreach (var ((poly, vert), _) in VisibilityGraph)
            {
                Vector2 vp = InflatedPolygons[poly][vert];
                if (SegmentClear(startPos, vp)) visStart++;
                if (SegmentClear(targetPos, vp)) visTarget++;
            }
            //Debug.Log($"[Replan] poly={InflatedPolygons.Count} edges={ObstacleEdges.Count} " + $"graphVerts={VisibilityGraph.Count} visStart={visStart} visTarget={visTarget}");
            //======
            // 1: find the visible vertices from the start and target positions
            foreach (var ((poly, vert), neighbors) in VisibilityGraph) 
            {
                Vector2 vertPos = InflatedPolygons[poly][vert];

                if (SegmentClear(startPos, vertPos)) startNeighbors.Add((poly, vert));
                if (SegmentClear(targetPos, vertPos)) targetNeighbors.Add((poly, vert));
            }
            
            if (startNeighbors.Count == 0 || targetNeighbors.Count == 0)
            {
                Debug.LogWarning("No visible neighbors for start or target, cannot find path.");
                SetPath(new List<Vector2> { targetPos });
                return;
            }

            // 2: A* search on the visibility graph
            var pathIndices = AStar(startNeighbors, targetNeighbors, startPos, targetPos);

            if (pathIndices == null || pathIndices.Count == 0)//no path found, fallback to direct path
            {
                Debug.LogWarning("No path found, fall back to direct path");
                SetPath(new List<Vector2> { targetPos });
                return;
            }

            // 3: convert the points index found by A* into a Vector2 path
            List<Vector2> finalPath = new List<Vector2>();

            foreach (var node in pathIndices)// add all the vertices found by A* to the final path
            {
                finalPath.Add(InflatedPolygons[node.poly][node.vert]);
            }
            
            finalPath.Add(targetPos);
            SetPath(finalPath);

        }
    }
    //check if the target is inside any inflated obstacles, if so, find a shadow target outside the obstacles to chase
    void UpdateTargetClear() 
    {
        Vector2 realTarget = target.position;
        // target not inside any inflated obstacles, use the real target
        if (!IsPointInAnyInflated(realTarget))
        {
            targetclear.position = realTarget;
            return;
        }


        else if (IsPointInAnyInflated(realTarget))
        {
            // 8 directions
            Vector2[] dirs =
            {
            Vector2.right, Vector2.left, Vector2.up, Vector2.down,
            new Vector2(1, 1).normalized, new Vector2(-1, 1).normalized,
            new Vector2(1, -1).normalized, new Vector2(-1, -1).normalized,
            };

            float bestDist = float.MaxValue;
            bool found = false;
            Vector2 best = Vector2.zero;

            // probe step: small enough to not overshoot thin exits
            float probeStep = TargetPushEpsilon * 0.5f;   // or a dedicated public field
            float probeMax = TargetPushEpsilon * 20f;    // or a dedicated public field

            foreach (var dir in dirs)
            {
                for (float d = probeStep; d <= probeMax; d += probeStep)
                {
                    Vector2 p = realTarget + dir * d;
                    if (!IsPointInAnyInflated(p))//find the first safe point outside all inflated polygons
                    {
                        // p is the first safe point outside all inflated polygons; push a bit further
                        Vector2 pushed = p + dir * TargetPushEpsilon;
                        if (!IsPointInAnyInflated(pushed)) p = pushed;

                        if (d < bestDist) { bestDist = d; best = p; found = true; }
                        break; // this direction found its exit, move on
                    }
                }
            }

            if (!found) // if no valid projection found, fallback to the real target. should never happen if the inflated obstacles are properly constructed
            {
                Debug.LogError("[TargetClear] projection failed, fallback to real target");
                targetclear.position = realTarget;
                return;
            }
            targetclear.position = best;
        }
    }
    bool IsPointInAnyInflated(Vector2 p)
    {
        foreach (var poly in InflatedPolygons)
            if (IsPointInPolygon(p, poly)) return true;
        return false;
    }
    List<(int poly, int vert)> AStar(
    List<(int poly, int vert)> startNodes,// the visible vertices ([poly, vert]) from the start position
    List<(int poly, int vert)> endNodes,// the visible vertices ([poly, vert]) from the target position
    Vector2 startPos,
    Vector2 targetPos)
    {
        var openSet = new HashSet<(int, int)>(startNodes);
        var cameFrom = new Dictionary<(int, int), (int, int)>();

        // gScore: the actual distance from the start node to this node
        var gScore = new Dictionary<(int, int), float>();
        // fScore: gScore + the heuristic distance to the end node (estimated)
        var fScore = new Dictionary<(int, int), float>();

        foreach (var node in startNodes)
        {
            Vector2 nodePos = InflatedPolygons[node.poly][node.vert];
            gScore[node] = Vector2.Distance(startPos, nodePos);
            fScore[node] = gScore[node] + Heuristic(node, endNodes, targetPos);
        }

        while (openSet.Count > 0)
        {
            // find the node with the lowest fScore (can be optimized with a priority queue, but direct iteration is fast enough at this scale)
            (int, int) current = default;
            float lowestF = float.MaxValue;
            foreach (var node in openSet)
            {
                float f = fScore.ContainsKey(node) ? fScore[node] : float.MaxValue;
                if (f < lowestF) { lowestF = f; current = node; }
            }

            // if the current node is a neighbor of the end node and can see the end node, we have found the path
            if (endNodes.Contains(current))
            {
                Vector2 currentPos = InflatedPolygons[current.Item1][current.Item2];
                //===
                bool clear = SegmentClear(currentPos, targetPos);
                //Debug.Log($"[A*] endNode reached current={current} clear={clear} currentPos={currentPos} targetPos={targetPos}");
                //===
                if (SegmentClear(currentPos, targetPos))
                {
                    // reverse the path from the end node to the start node using cameFrom
                    List<(int, int)> path = new List<(int, int)>();
                    var curr = current;
                    while (cameFrom.ContainsKey(curr))
                    {
                        path.Add(curr);
                        curr = cameFrom[curr];
                    }
                    path.Add(curr);//
                    path.Reverse();
                    return path;
                }
            }

            openSet.Remove(current);

            // iterate over all neighbors
            foreach (var neighbor in VisibilityGraph[current])
            {
                Vector2 curPos = InflatedPolygons[current.Item1][current.Item2];
                Vector2 nbrPos = InflatedPolygons[neighbor.poly][neighbor.vert];

                float tentativeG = gScore[current] + Vector2.Distance(curPos, nbrPos);

                if (!gScore.ContainsKey(neighbor) || tentativeG < gScore[neighbor])
                {
                    cameFrom[neighbor] = current;
                    gScore[neighbor] = tentativeG;
                    fScore[neighbor] = tentativeG + Heuristic(neighbor, endNodes, targetPos);

                    if (!openSet.Contains(neighbor)) openSet.Add(neighbor);
                }
            }
        }
        //=========
        Debug.Log("!!openSet.Count <= 0!! A* returning null!");
        //=========
        return null; // no path found
    }

    // helper function: estimate the heuristic distance from a node to the target (distance to the nearest end neighbor + distance from the end neighbor to the target)
    float Heuristic((int, int) node, List<(int, int)> endNodes, Vector2 targetPos)
    {
        Vector2 nodePos = InflatedPolygons[node.Item1][node.Item2];
        float minDist = float.MaxValue;
        foreach (var end in endNodes)
        {
            Vector2 endPos = InflatedPolygons[end.Item1][end.Item2];
            float dist = Vector2.Distance(nodePos, endPos) + Vector2.Distance(endPos, targetPos);
            if (dist < minDist) minDist = dist;
        }
        return minDist;
    }

    void SetPath(List<Vector2> newPath)
    {
        pathQueue.Clear();
        foreach (var p in newPath)
        {
            pathQueue.Enqueue(p);
        }

        if (pathQueue.Count > 0)
        {
            enemy.NextWaypoint = pathQueue.Dequeue();// set the next waypoint to the first point in the path immediately
        }
    }
    #endregion // Pathfinding End

    void AdvancePath() 
    {
        // if the enemy has reached the next waypoint, advance to the next one in the queue
        if (pathQueue.Count > 0)
        {
            enemy.NextWaypoint = pathQueue.Dequeue();
        }
        else
        {
            //immediately replan if the path queue is empty to directly chase the target
            ReplanTimer = 0f;
        }
    }
    float AngleTo(Vector2 p)
    {
        Vector2 c = GetEnemyCenter();
        Vector2 d = p - c;
        float deg = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg;
        return Mathf.Repeat(deg, 360f);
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
        Gizmos.color = new Color(1f, 0f, 0f, 0.1f);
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

        // 5. path queue (green spheres and lines)
        Gizmos.color = Color.green;
        Vector2 prev = GetEnemyCenter();
        if (enemy != null)
        {
            Gizmos.DrawSphere(enemy.NextWaypoint, 0.12f);
            Gizmos.DrawLine(prev, enemy.NextWaypoint);
            prev = enemy.NextWaypoint;
        }
        foreach (var p in pathQueue)
        {
            Gizmos.DrawSphere(p, 0.1f);
            Gizmos.DrawLine(prev, p);
            prev = p;
        }

        // 6. targetclear (blue sphere)
        Gizmos.color = Color.blue;
        if (targetclear != null)
            Gizmos.DrawSphere(targetclear.position, 0.15f);
    }
}