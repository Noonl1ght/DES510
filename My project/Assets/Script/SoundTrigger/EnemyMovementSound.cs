using FMODUnity;
using System.Collections;
using UnityEngine;
using UnityEngine.Assemblies;



public class EnemyMovementSound : MonoBehaviour
{
    public FMODUnity.StudioEventEmitter EnemyMove;
    public FMODUnity.StudioEventEmitter EnemyRotate;
    public FOV_2 FOV;
    private bool Moving = false;
    private bool WasMoving = false;
    private bool Rotating = false;
    private bool WasRotating = false;

    private float LastX = 0f;
    private float LastY = 0f;
    private float Rotation = 0f;
    private float LastRotation = 0f;
    void Update()
    {
        var CurrentX = transform.position.x;
        var CurrentY = transform.position.y;

        Moving = (CurrentX != LastX) || (CurrentY != LastY);

        if (Moving != WasMoving) {
            if (Moving) 
            {
                EnemyMove.Play(); 
                Debug.Log("Enemy is moving play");
            }
            else 
            {
                EnemyMove.SetParameter("Scanning1", 1);
                Debug.Log("Enemy is moving play stop");
            }
            ;
        }
        
        Rotation = FOV.ViewDirectionCurrent;
        Rotating = (Rotation != LastRotation);

        if (Rotating != WasRotating) {
            if (Rotating) 
            {
                EnemyRotate.Play();
                Debug.Log("Enemy is rotating play");
            }
            else 
            {
                EnemyRotate.Stop();
                Debug.Log("Enemy is rotating play stop");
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
