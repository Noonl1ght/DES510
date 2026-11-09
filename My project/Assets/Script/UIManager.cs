using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject activeItem;
    public TMP_Text itemDescription;
    [SerializeField] private DialogueObject itemData;

    public void OnItemPress()
    {
        itemDescription.text = "";

        string[] temp = itemData.Dialogue;

        foreach (string text in temp)
        {
            itemDescription.text += text;
            itemDescription.text += "\n\n";
        }
        //itemDescription.text = itemData.Dialogue[Random.Range(0, itemData.Dialogue.Length)];
        activeItem.SetActive(true);
    }
}
