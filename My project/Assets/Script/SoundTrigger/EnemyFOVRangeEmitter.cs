using System.Collections;
using System.Data;
using UnityEngine;

public class EnemyFOVRangeEmitter : MonoBehaviour
{
    public GameObject LoopEmitter;
    public FOV_2 FOV;
    public float RangeOffset = 0f;
    public float AngleOffset = 0f;
    [Range(0,5)]public float ToleranceTime = 0f; //Tolerance time before stopping the tense music when player is out of range
    public bool PlayerInRange { get; private set; }

    private float OutOfRangeTimer = 0f;
    private bool TriggeredTenseMusic = false;

    [SerializeField] private GameObject TriggerGlobalVolume;

    private void Start()
    {
        StartCoroutine(FOVCheck());
    }
    private Vector2 GetViewDirection()
    {
        float rad = FOV.ViewDirectionCurrent * Mathf.Deg2Rad;
        return new Vector2(Mathf.Sin(rad), Mathf.Cos(rad));
    }
    private IEnumerator FOVCheck()
    {
        WaitForSeconds wait = new WaitForSeconds(0.2f);

        while (true)
        {
            yield return wait;
            PlayerInRange = false;//reset to false, if all checks pass, it will be set to true

            var radius = FOV.radius + RangeOffset;
            var angle = FOV.angle + AngleOffset;

            Vector2 origin = transform.position;
            Vector2 toPlayer = (Vector2)FOV.playerRef.transform.position - origin;
            float sqrDist = toPlayer.sqrMagnitude;      // use sqrMagnitude to avoid sqrt calculation

            // 1. distance
            if (sqrDist > radius * radius) continue;     //dist > radius
            float dist = Mathf.Sqrt(sqrDist);
            // 2. angle
            Vector2 viewDir = GetViewDirection();
            float angleToTarget = Vector2.Angle(viewDir, toPlayer.normalized);
            if (angleToTarget > (angle) / 2f) continue;

            // 3. block
            RaycastHit2D hit = Physics2D.Raycast(origin, toPlayer.normalized, dist, FOV.wallLayers);
            if (hit.collider != null)
            {
                // blocked
                Debug.Log($"ray hit: {hit.collider.name}, Layer: {LayerMask.LayerToName(hit.collider.gameObject.layer)}");
                continue;
            }

            PlayerInRange = true; // all checks passed, Player in range
            OutOfRangeTimer = 0f; // reset timer when player is in range
            //Debug.Log("Player in loop emitter range");
        }
    }

    private void Update()
    {
        if (!PlayerInRange) 
        { 
            OutOfRangeTimer += Time.deltaTime;
            if (OutOfRangeTimer >= ToleranceTime && TriggeredTenseMusic)
            {
                TriggeredTenseMusic = false;
                LoopEmitter.GetComponent<FMODUnity.StudioEventEmitter>().SetParameter("TenseFlag", 0); //replace with stop tense music parameter
                Debug.Log("Player out of tense loop emitter range, stop tense music");
            }
        }
        else
        {
            if (TriggeredTenseMusic == false)
            {
                TriggeredTenseMusic = true;
                //LoopEmitter.GetComponent<FMODUnity.StudioEventEmitter>().Play();
                LoopEmitter.GetComponent<FMODUnity.StudioEventEmitter>().SetParameter("TenseFlag", 1);//replace with start tense music parameter
                Debug.Log("Player in loop emitter range, start tense music");
            }
        }

    }
}
