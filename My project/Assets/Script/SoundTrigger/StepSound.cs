using FMODUnity;
using UnityEngine;

public class StepSound : MonoBehaviour
{
    public StudioEventEmitter LeftStep;
    public StudioEventEmitter RightStep;


    public void StepSoundLeft()
    {
        LeftStep.Play();
    }
    public void StepSoundRight()
    {
        RightStep.Play();
    }
}
