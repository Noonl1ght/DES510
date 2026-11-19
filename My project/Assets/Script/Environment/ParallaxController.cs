using UnityEngine;

public class ParallaxController : MonoBehaviour
{
    float startingPosX;
    [SerializeField]GameObject cameraPos;

    [Range(0f, 1f)]
    [SerializeField] float parallaxEffect;

    private void Start()
    {
        startingPosX = transform.position.x;
    }

    private void FixedUpdate()
    {
        float distance = cameraPos.transform.position.x * parallaxEffect;

        transform.position = new Vector3(startingPosX + distance, transform.position.y, transform.position.z);
    }
}
