using UnityEngine;
using FMODUnity;
using FMOD.Studio;


public class StopAmbience : MonoBehaviour
{
  

    void Start()
    {
        RuntimeManager.GetBus("bus:/Ambience").stopAllEvents(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
   
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
