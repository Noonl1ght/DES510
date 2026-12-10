using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using FMODUnity;

public class InventoryPanelController : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] InventoryState currentState = InventoryState.Storybook;
    InventoryState previousState;
    [SerializeField]Movement playerMovement;

    [SerializeField] GameObject itemHoverName;

    [SerializeField] private GameObject storybookHeader;
    [SerializeField] private GameObject inventoryHeader;
    [SerializeField] private GameObject storybookPanel;
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private GameObject InventoryDescription;

    [SerializeField] private TMP_Text itemName;
    [SerializeField] private TMP_Text ItemDescription;
    [SerializeField] private Image ItemImage;

    private void Awake()
    {
        playerMovement = FindAnyObjectByType<Movement>();
    }

    private void OnEnable()
    {
        currentState = InventoryState.Storybook;
        previousState = currentState;
        CloseItemDescription();
        itemHoverName.SetActive(false);

        EventSystem.current.SetSelectedGameObject(null);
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
    public void BackButton()
    {
        //Close item description
        if (currentState == InventoryState.ItemDescription)
        {
            FMODUnity.RuntimeManager.PlayOneShot("event:/UI/menuClick");
            CloseItemDescription();
            return;
        }

        //leave inventory
        playerMovement.OpenInventory();
    }

    public void ShowItemDescription(ItemObject itemObject)
    {
        InventoryDescription.SetActive(true);
        storybookHeader.SetActive(false);
        inventoryHeader.SetActive(false);
        itemHoverName.SetActive(false) ;
        storybookPanel.SetActive(false);
        inventoryPanel.SetActive(false);
        previousState = currentState;
        currentState = InventoryState.ItemDescription;

        itemName.text = itemObject.itemName;
        ItemDescription.text = itemObject.Description;
        ItemImage.sprite = itemObject.fullImage;
        ItemImage.SetNativeSize();
    }

    public void CloseItemDescription()
    {
        InventoryDescription.SetActive(false);
        storybookHeader.SetActive(true);
        inventoryHeader.SetActive(true);
        itemHoverName.SetActive(true);
        storybookPanel.SetActive(true);
        inventoryPanel.SetActive(true);
        currentState = previousState;
    }

    
}

public enum InventoryState
{
    Storybook,
    Inventory,
    ItemDescription,
}