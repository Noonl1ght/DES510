using UnityEngine;

public class ClosedDoor : MonoBehaviour
{
    [SerializeField] private GameObject OpenedDoor;

    private void OnEnable()
    {
        OpenedDoor?.SetActive(false);
    }
    private void OnDisable()
    {
        OpenedDoor?.SetActive(true);
    }
}

