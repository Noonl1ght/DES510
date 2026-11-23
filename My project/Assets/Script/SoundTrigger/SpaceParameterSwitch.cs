using FMODUnity;
using UnityEngine;
using System;

public class SpaceParameterSwitch : MonoBehaviour
{
    public EdgeCollider2D SwitchBody;
    public CapsuleCollider2D Player;
    public StudioEventEmitter AmbienceLoop;
    [Range((float)0.01, (float)0.5)] public float SpaceSwitchDamper = 0.8f;

    [Range(0,1)] public float UpRightSpaceValue = 0f;
    [Range (0,1)] public float DownLeftSpaceValue = 0f;
    private Vector2 EnterPosition;
    private Vector2 ExitPosition;
    private float TargetSpaceValue = 0f;
    private float CurrentSpaceValue = 0f;
    [Range(0, 2)] public int UpperAreaAmbienceLoopParameter;
    [Range(0, 2)] public int LowerAreaAmbienceLoopParameter;

    private void Awake()
    {
        Player = GameObject.FindGameObjectWithTag("Player").GetComponent<CapsuleCollider2D>();
     

    }
    void OnTriggerEnter2D(Collider2D Other)
    {
        if (Other == Player)
        {
            
            EnterPosition = Other.transform.position;

        }
    }

    void OnTriggerExit2D(Collider2D Other)
    {
        if (Other == Player)
        {

            ExitPosition = Other.transform.position;

            if (EnterPosition.y - ExitPosition.y > 0)//player go from right to left/up to down
            {
                TargetSpaceValue = DownLeftSpaceValue;
                AmbienceLoop.SetParameter("OnAndOff", LowerAreaAmbienceLoopParameter);

               
            }
            else
            {
                TargetSpaceValue = UpRightSpaceValue;
                AmbienceLoop.SetParameter("OnAndOff", UpperAreaAmbienceLoopParameter);

               

            }
        }
    }


    void Update ()
    {
        if (CurrentSpaceValue == TargetSpaceValue) return;
        else
        {
            if (Math.Abs(CurrentSpaceValue - TargetSpaceValue) > 0.001)
            {
                CurrentSpaceValue = CurrentSpaceValue + SpaceSwitchDamper * (TargetSpaceValue - CurrentSpaceValue);
            }
            else CurrentSpaceValue = TargetSpaceValue;

        RuntimeManager.StudioSystem.setParameterByName("SpaceOpen_Closed", CurrentSpaceValue);
        }
    }
}
