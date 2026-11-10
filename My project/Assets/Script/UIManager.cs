using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject activeItem;
    public TMP_Text itemDescription;
    [SerializeField] private DialogueObject itemData;
    [SerializeField] private GameObject KeyItemInventory;
    [SerializeField] private GameObject UnknownItemInventory;
    [SerializeField] private GameObject TargetItem;

    public void OnItemPress()
    {
        itemDescription.text = "";

        string[] temp = itemData.Dialogue;

        foreach (string text in temp)
        {
            itemDescription.text += text;
            itemDescription.text += "\n\n";
        }

        if(KeyItemInventory.activeSelf)
        {
            activeItem.SetActive(true);
        }
        else
        {
            activeItem.SetActive(false);
        }
    }

    public void Update()
    {
        if(TargetItem == null)
        {
            UnknownItemInventory.SetActive(false);
            KeyItemInventory.SetActive(true);
        }
    }
}
