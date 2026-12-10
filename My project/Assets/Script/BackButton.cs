using TMPro;
using UnityEngine;
using FMODUnity;

public class BackButton : MonoBehaviour
{
    public TMP_Text itemDescription;
    public GameObject activeItem;
    [SerializeField]InventoryPanelController inventoryPanelController;

    private void Awake()
    {
        inventoryPanelController = FindAnyObjectByType<InventoryPanelController>();
    }

    public void OnItemPress()
    {
        itemDescription.text = "";
        FMODUnity.RuntimeManager.PlayOneShot("event:/UI/menuClick");
        inventoryPanelController.BackButton();
    }
}
