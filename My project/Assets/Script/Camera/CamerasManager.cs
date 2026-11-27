using UnityEngine;
using System.Collections.Generic;
using Unity.Cinemachine;

public class CamerasManager : MonoBehaviour
{
    [SerializeField] List<CinemachineCamera> cameras = new List<CinemachineCamera>();
    public CinemachineCamera activeCamera;

    public void SwitchCamera(CinemachineCamera newCamera)
    {
        newCamera.Priority = 10;
        activeCamera = newCamera;

        foreach (CinemachineCamera cam in cameras)
        {
            if(cam != activeCamera)
            {
                cam.Priority = 0;
            }
        }
    }

    public void RegisterCamera(CinemachineCamera addCamera)
    {
        cameras.Add(addCamera);
    }

    public void UnregisterCamera(CinemachineCamera removeCamera)
    {
        cameras.Add(removeCamera);
    }
}
