using UnityEngine;
using FMODUnity;

public class InventorySwitch : MonoBehaviour
{
    [SerializeField] InventoryState switchToPanel;
    [SerializeField] InventoryPanelController inventoryPanelController;

    private void Awake()
    {
        inventoryPanelController = FindAnyObjectByType<InventoryPanelController>();
    }
    public void SwitchPanel()
    {
        inventoryPanelController.SwitchInventoryPanel(switchToPanel);
        FMODUnity.RuntimeManager.PlayOneShot("event:/UI/menuClick");
    }
}
