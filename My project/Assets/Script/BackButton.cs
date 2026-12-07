using TMPro;
using UnityEngine;

public class BackButton : MonoBehaviour
{
    public TMP_Text itemDescription;
    public GameObject activeItem;
    private GameObject currentSpritePrefab;

    public void OnItemPress()
    {
        itemDescription.text = "";
        FMODUnity.RuntimeManager.PlayOneShot("event:/ItemSelect");
        activeItem.SetActive(false);
    }
}
