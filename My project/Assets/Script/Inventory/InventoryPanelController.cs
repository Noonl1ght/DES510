using UnityEngine;

public class InventoryPanelController : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] InventoryState currentState = InventoryState.Storybook;
    [SerializeField] GameObject itemName;

    private void OnEnable()
    {
        currentState = InventoryState.Storybook;
        itemName.SetActive(false);
    }
    public void SwitchInventoryPanel(InventoryState newState)
    {
        if (currentState == newState)
            return;

        switch (newState)
        {
            case (InventoryState.Storybook):
                animator.SetTrigger("SwitchToKey");
                break;

            case (InventoryState.Inventory):
                animator.SetTrigger("SwitchToNarrative");
                break;
        }
        currentState = newState;
    }
}

public enum InventoryState
{
    Storybook,
    Inventory,
    ItemDescription,
}