using UnityEngine;

public class ClosedDoor : MonoBehaviour
{
    [SerializeField] private GameObject OpenedDoor;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        OpenedDoor.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnDisable()
    {
        OpenedDoor?.SetActive(true);
    }

}

