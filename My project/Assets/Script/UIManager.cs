using NUnit.Framework;
using TMPro;
using UnityEngine;
using System.Collections.Generic;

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

        List<string> temp = new List<string>();

        foreach (DialogueData data in itemData.Data) //extracting string from each data object
        {
            temp.Add(data.dialogue);
        }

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
