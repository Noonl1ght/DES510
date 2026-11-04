using UnityEngine;

public class OneSideOpenDoor : MonoBehaviour
{
    public GameObject Door;

    void Start()
    {
        
    }

    void Update()
    {
        
    }
    private void OnTriggerEnter(UnityEngine.Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Destroy(Door);
        }
    }
}
