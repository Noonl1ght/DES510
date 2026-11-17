using UnityEngine;

public class OneSideOpenDoor : MonoBehaviour
{
    public GameObject[] Door;
    [SerializeField] private float OpenTime = 1f;
    private float OpenTimer;
    private ScreenTransition transition;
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
        if (other.CompareTag("Player"))
        {
            transition.TransitionOut();
            OpenTimer = OpenTime;
            return;
        }
        Debug.LogError("Non-player object entered the trigger.");
    }

}
