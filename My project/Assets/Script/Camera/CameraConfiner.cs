using UnityEngine;
using Unity.Cinemachine;

public class CameraConfiner : MonoBehaviour
{
    [SerializeField] CinemachineCamera camera;
    [SerializeField] CamerasManager camerasManager;
    

    private void Awake()
    {
        camera.Target.TrackingTarget = GameObject.FindGameObjectWithTag("Player").transform;
        camerasManager = FindAnyObjectByType<CamerasManager>();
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
        camerasManager.SwitchCamera(camera);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        
    }
}
