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

    private Inventory inventory;
    private Transform itemSlotContainer;
    private Transform itemSlotTemplate;

    private void Awake()
    {
        itemSlotContainer = transform.Find("itemSlotContainer");
        itemSlotTemplate = itemSlotContainer.Find("itemSlotTemplate");
    }

    public void SetInventory(Inventory inventory)
    {
        this.inventory = inventory;
    }

    public void OnItemPress()
    {
        itemDescription.text = "";

        string[] temp = itemData.Dialogue;

        foreach (string text in temp)
        {
            itemDescription.text += text;
            itemDescription.text += "\n\n";
        }
    }

    public void Update()
    {
        if(TargetItem == null)
        {
            UnknownItemInventory.SetActive(false);
            KeyItemInventory.SetActive(true);
            activeItem.SetActive(true);
        }
    }
}
