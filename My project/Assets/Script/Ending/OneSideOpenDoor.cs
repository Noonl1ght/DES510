using UnityEngine;
using FMODUnity;

public class OneSideOpenDoor : MonoBehaviour
{
    public GameObject[] Door;
    [SerializeField] private float OpenTime = 1f;
    private float OpenTimer;
    private ScreenTransition transition;
    private bool hasopened = false;// Flag to ensure the door opens only once
    void Start()
    {
        transition = Object.FindAnyObjectByType<ScreenTransition>();
    }

    void FixedUpdate()
    {
        if (OpenTimer > 0)
        {
            OpenTimer -= Time.deltaTime;
            if (OpenTimer <= 0)
            {
                foreach(GameObject door in Door)
                {
                    door.SetActive(false);
                }
                transition.TransitionIn();
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !hasopened)
        {
            transition.TransitionOut();
            OpenTimer = OpenTime;
            hasopened = true;
            FMODUnity.RuntimeManager.PlayOneShot("event:/gateDoor");
            return;
        }
        Debug.LogError("Non-player object entered the trigger.");
    }

}
