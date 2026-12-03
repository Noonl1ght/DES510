using UnityEngine;

public class CustomCameraSwitch : MonoBehaviour
{
    [SerializeField] CameraConfiner cameraConfiner;

    private void Start()
    {
        cameraConfiner = GetComponentInParent<CameraConfiner>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "CameraTrack")
        {
            cameraConfiner.SwitchToConfinerCamera();
        }
    }
}
