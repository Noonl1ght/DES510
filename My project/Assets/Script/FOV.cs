using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class FOV : MonoBehaviour

{
    public float radius = 5f;
    [Range(1, 360)]public float angle = 45f;
    public LayerMask targetlayer;
    public LayerMask wallLayers;

    public GameObject playerRef;
    public bool CanSeePlayer { get; private set; }
    void Start()
    {
        playerRef = GameObject.FindGameObjectWithTag("Player");
        StartCoroutine(FOVCheck());
    }

    private IEnumerator FOVCheck()
    {
        WaitForSeconds wait = new WaitForSeconds(0.2f);

            while (true)
        {
            yield return null;
            fieldOfView();
        }
    }

    private void fieldOfView()
    {
        Collider2D[] rangeCheck = Physics2D.OverlapCircleAll(transform.position, radius, targetlayer);

        if(rangeCheck.Length > 0)
        {
            Transform target = rangeCheck[0].transform;
            Vector2 directionToTarget = (target.position - transform.position).normalized;

            if (Vector2.Angle(transform.up, directionToTarget) < angle / 2)
            {
                float distanceToTarget = Vector2.Distance(transform.position, target.position);

                if (!Physics2D.Raycast(transform.position, directionToTarget, distanceToTarget, wallLayers))
                    CanSeePlayer = true;
                else
                    CanSeePlayer = false;
            }
            else if (CanSeePlayer)
                CanSeePlayer = false;
        }
    }
}
