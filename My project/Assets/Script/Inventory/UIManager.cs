using FMODUnity;
using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEditorInternal.Profiling.Memory.Experimental;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    private Inventory inventory;
    private GameObject currentSpritePrefab;

    public void OnItemPress()
    {
        FMODUnity.RuntimeManager.PlayOneShot("event:/ItemSelect");
        List<string> temp = new List<string>();
    }

    public void SetInventory(Inventory inventory)
    {
        this.inventory = inventory;
    }




    private void HandleSprite(DialogueData dialogueData)
    {
        if (dialogueData.spritePrefab == null)
        {
            Debug.Log("do nothing return");
            return;
        }

        if (currentSpritePrefab != null)
        {
            Debug.Log("sprite destroy");
            Destroy(currentSpritePrefab);
            currentSpritePrefab = null;
        }
    }
}
