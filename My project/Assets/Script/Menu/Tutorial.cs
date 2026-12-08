using UnityEngine;
using UnityEngine.InputSystem;

public class Tutorial : MonoBehaviour
{
    private InputAction _IAPickup;
    [SerializeField] private GameObject tutorialScreen;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _IAPickup = InputSystem.actions.FindAction("Interact");

    }

    private void Update()
    {

        if (_IAPickup.WasPressedThisFrame())
        {
            tutorialScreen.SetActive(false);
        }
    }
}
