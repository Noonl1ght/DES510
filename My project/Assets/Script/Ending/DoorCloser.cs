using UnityEngine;

public class DoorCloser : MonoBehaviour
{
    [SerializeField] private GameObject TargetDoor;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Close the door by disabling the collider
            TargetDoor.SetActive(true);
            Debug.Log("Door closed.");
        }
    }
}
