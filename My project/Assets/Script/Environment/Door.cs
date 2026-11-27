using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using FMODUnity;
using System.Collections;
using Unity.Cinemachine;

public class Door : MonoBehaviour, IInteractable
{
    [Header("Reference")]
    [SerializeField] ScreenTransition screenTransition;
    [SerializeField] private GameObject DB;
    [SerializeField] private GameObject buttonText;
    [SerializeField] StudioEventEmitter InteractSound;
    [SerializeField] CamerasManager camerasManager;
    [SerializeField] CinemachineCamera wideCamera;
    CinemachineCamera previousCamera;
    

    [Header("Config")] 
    [SerializeField] int sceneIndex;
    [SerializeField] float sceneTransitionTime = 1.5f;
    
    bool HasPlayed;
    private InputAction _IAPickup;

    //private bool InRange;

    void Awake()
    {
        buttonText.SetActive(false);
        camerasManager = FindAnyObjectByType<CamerasManager>();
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
            //InRange = true;
            buttonText.SetActive(true);
            movement.Interactable = this;

            previousCamera = camerasManager.activeCamera;
            camerasManager.SwitchCamera(wideCamera);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") && other.TryGetComponent(out Movement movement))
        {
            movement.Interactable = null;
            buttonText.SetActive(false);
            camerasManager.SwitchCamera(previousCamera);
        }
    }

    //Referencing movment and Dialogue Script to interact with object.
    public void Interact(Movement movement)
    {
        if (!HasPlayed)
        {
            HasPlayed = true;
            if (InteractSound != null)
            {
                InteractSound.Play();   
            }
            screenTransition.TransitionOut();
            StartCoroutine(WaitForEffects());
        }
        
    }

    private IEnumerator WaitForEffects()
    {
        yield return new WaitForSeconds(sceneTransitionTime);
        SceneManager.LoadScene(sceneIndex);
    }
}
