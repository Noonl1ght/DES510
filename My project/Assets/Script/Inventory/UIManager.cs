using FMODUnity;
using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEditorInternal.Profiling.Memory.Experimental;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    private GameObject currentSpritePrefab;

    public void OnItemPress()
    {
        FMODUnity.RuntimeManager.PlayOneShot("event:/ItemSelect");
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
