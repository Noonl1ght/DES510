using FMODUnity;
using System.Collections;
using UnityEngine;
using UnityEngine.Assemblies;



public class EnemyMovementSound : MonoBehaviour
{
    public FMODUnity.StudioEventEmitter EnemyMove;
    public FMODUnity.StudioEventEmitter EnemyRotate;
    public FOV_2 FOV;
    private EnemyPatrol EnemyPatrol;
    private bool Moving = false;
    private bool WasMoving = false;
    private bool Rotating = false;
    private bool WasRotating = false;

    private float LastX = 0f;
    private float LastY = 0f;
    private float Rotation = 0f;
    private float LastRotation = 0f;

    void Start()
    {
        EnemyPatrol = GetComponent<EnemyPatrol>();
    }
    void Update()
    {
        var CurrentX = transform.position.x;
        var CurrentY = transform.position.y;

        Moving =
            EnemyPatrol.WaitTime <= 0; //&&
            //((Vector2)EnemyPatrol.transform.position - (EnemyPatrol.NextWaypoint)).sqrMagnitude > 0;

        if (Moving != WasMoving) {
            if (Moving) 
            {
                EnemyMove.Play(); 
            }
            else 
            {
                EnemyMove.SetParameter("Scanning1", 1);
            }
            ;
        }
        
        Rotation = FOV.ViewDirectionCurrent;
        Rotating = (Rotation != LastRotation);

        if (Rotating != WasRotating) {
            if (Rotating) 
            {
                EnemyRotate.Play();
            }
            else 
            {
                EnemyRotate.Stop();
            }
            ;
        }

        LastX = CurrentX;
        LastY = CurrentY;
        WasMoving = Moving;

        LastRotation = Rotation;
        WasRotating = Rotating;
    }
}
