using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using FMODUnity;
using System.Collections;

public class Door : MonoBehaviour, IInteractable
{
    [SerializeField] private GameObject DB;

    [SerializeField] private GameObject buttonText;
    [SerializeField] int sceneIndex;
    [SerializeField] float sceneTransitionTime = 2;
    public StudioEventEmitter InteractSound;
    bool HasPlayed;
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
        if (!HasPlayed && InteractSound != null)
        {
            InteractSound.Play();
            HasPlayed = true;
        }
        StartCoroutine(WaitForEffects());
    }

    private IEnumerator WaitForEffects()
    {
        yield return new WaitForSeconds(sceneTransitionTime);
        SceneManager.LoadScene(sceneIndex);
    }
}
