using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Door : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject DB;

    [SerializeField] private GameObject buttonText;
    [SerializeField] int sceneIndex;

    private InputAction _IAPickup;

    private bool InRange;

    void Awake()
    {
        buttonText.SetActive(false);
    }

    void Start()
    {
        _IAPickup = InputSystem.actions.FindAction("Interact");
    }

    //On entering trigger area around object allow player to interact with object.
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent(out Movement movement))
        {
            InRange = true;
            buttonText.SetActive(true);
            movement.Interactable = this;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent(out Movement movement))
        {
            if (movement.Interactable is ItemDestruction itemDestruction && itemDestruction == this)
            {
                InRange = false;
                movement.Interactable = null;
                buttonText.SetActive(false);
            }
        }
    }

    //Referencing movment and Dialogue Script to interact with object.
    public void Interact(Movement movement)
    {
        SceneManager.LoadScene(sceneIndex);
    }
}
