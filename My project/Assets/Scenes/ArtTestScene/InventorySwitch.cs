using UnityEngine;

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
    }
}
