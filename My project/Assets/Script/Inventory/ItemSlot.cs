using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;
using FMODUnity;

public class ItemSlot : MonoBehaviour
{
    [SerializeField] private Image m_icon;
    public ItemObject itemObject;
    [SerializeField] private GameObject InventoryDescription;
    [SerializeField] private GameObject itemName;
    [SerializeField] private GameObject ItemDescription;
    [SerializeField] private GameObject ItemImage;

    [SerializeField] private GameObject ItemHoverName;

    public void Set(InventoryItem item)
    {
        itemObject = item.data;
        m_icon.sprite = itemObject.icon;
        m_icon.SetNativeSize();
    }

    public void OnItemPress()
    {
        FMODUnity.RuntimeManager.PlayOneShot("event:/UI/MenuSelect");
        InventoryDescription.SetActive(true);
        SetDescriptionData();
    }

    private void SetDescriptionData()
    {
        itemName.GetComponent<TMP_Text>().text = itemObject.itemName;
        ItemDescription.GetComponent<TMP_Text>().text = itemObject.Description;
        ItemImage.GetComponent<Image>().sprite = itemObject.fullImage;
        ItemImage.GetComponent<Image>().SetNativeSize();
    }

    public void OnPointerEnter()
    {
        ItemHoverName.SetActive(true);
        ItemHoverName.GetComponent<TMP_Text>().text = itemObject.itemName;
    }

    public void OnPointerExit()
    {
        ItemHoverName.SetActive(false);
        ItemHoverName.GetComponent<TMP_Text>().text = "";

    }

}
