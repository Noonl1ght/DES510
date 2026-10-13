using UnityEngine;
using TMPro;

public class PlayerInteraction : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] private float Range = 5f;
    [SerializeField] private LayerMask LayerMask;

    [SerializeField] private TMP_Text InteractionText;

    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
    }

    private void HandleRayCasting()
    {
        RaycastHit hit;
        if (!Physics.Raycast(mainCamera.transform.position, mainCamera.transform.forward, out hit, Range, LayerMask))
            return;

        if (!hit.collider.TryGetComponent(out IInteractable interactable))
        {
            InteractionText.text = " ";
            return;
        }

        InteractionText.text = interactable.InteractionText;
        if (Input.GetKeyDown(KeyCode.E))
            interactable.Interact();
    }

    // Update is called once per frame
    void Update()
    {
        HandleRayCasting();
    }
}
