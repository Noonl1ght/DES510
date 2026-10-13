using JetBrains.Annotations;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ObjectInteraction : MonoBehaviour, IInteractable
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created

        [SerializeField] private string InteractText = "[E] to interact";

        public void Interact()
    {
        Debug.Log("Interacted with cropse");
    }

    public string InteractionText { get { return InteractText; } }
}