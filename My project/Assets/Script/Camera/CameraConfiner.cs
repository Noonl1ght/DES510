using UnityEngine;
using Unity.Cinemachine;
using System;
using System.Collections.Generic;

public class CameraConfiner : MonoBehaviour
{
    [SerializeField] CinemachineCamera camera;
    [SerializeField] CamerasManager camerasManager;
    [SerializeField] List<CustomCameraSwitch> cameraSwitch;
    

    private void Awake()
    {
        camera.Target.TrackingTarget = GameObject.FindGameObjectWithTag("CameraTrack").transform;
        camerasManager = FindAnyObjectByType<CamerasManager>();
        cameraSwitch = new List<CustomCameraSwitch>(GetComponentsInChildren<CustomCameraSwitch>());

        if (camerasManager == null)
            Debug.LogWarning("CameraConfier:" + this.gameObject.name + "couldn't find a CameraManager");
    }

    private void OnEnable()
    {
        camerasManager.RegisterCamera(this.camera);
    }

    private void OnDisable()
    {
        camerasManager.UnregisterCamera(this.camera);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(cameraSwitch.Count > 0)
        {
            Debug.Log("There are custom switch");
            return;
        }

        if(collision.gameObject.tag == "CameraTrack")
        {
            Debug.Log("There area no custom switch, using default confiner as collider");
            SwitchToConfinerCamera();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        
    }

    public void SwitchToConfinerCamera()
    {
        camerasManager.SwitchCamera(camera);
    }
}
