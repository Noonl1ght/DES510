using UnityEngine;

public class InventorySwitch : MonoBehaviour
{
    [SerializeField] InventoryState switchToPanel;
    [SerializeField] InventoryPanelController inventoryPanelController;

    public void SwitchPanel()
    {
        inventoryPanelController.SwitchInventoryPanel(switchToPanel);
    }
}
