using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;
using FMODUnity;

public class ItemSlot : MonoBehaviour
{
    [SerializeField] private Image m_icon;
    public ItemObject itemObject;
    [SerializeField] private GameObject ItemHoverName;

    [SerializeField] InventoryPanelController inventoryPanelController;
    public void Set(InventoryItem item)
    {
        itemObject = item.data;
        m_icon.sprite = itemObject.icon;
        m_icon.SetNativeSize();
    }

    public void OnItemPress()
    {
        FMODUnity.RuntimeManager.PlayOneShot("event:/UI/MenuSelect");
        inventoryPanelController.ShowItemDescription(itemObject);
    }

    public void OnPointerEnter()
    {
        FMODUnity.RuntimeManager.PlayOneShot("event:/UI/InvHover");
        ItemHoverName.SetActive(true);
        ItemHoverName.GetComponent<TMP_Text>().text = itemObject.itemName;
    }

    public void OnPointerExit()
    {
        ItemHoverName.SetActive(false);
        ItemHoverName.GetComponent<TMP_Text>().text = "";

    }

}
