using UnityEngine;
using Unity.Cinemachine;

public class CameraConfiner : MonoBehaviour
{
    [SerializeField] CinemachineCamera camera;
    [SerializeField] CamerasManager camerasManager;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        camerasManager.SwitchCamera(camera);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        
    }
}
