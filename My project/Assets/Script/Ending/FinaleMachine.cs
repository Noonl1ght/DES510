using UnityEngine;

public class FinaleMachine : MonoBehaviour
{
    public GameObject[] DoorToOpen;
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
            foreach (GameObject Door in DoorToOpen)
            {
                Destroy(Door);
            }
        }
    }
}
