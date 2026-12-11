using UnityEngine;
using System;

public class Tutorial : MonoBehaviour
{



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.SetActive(true);
        Invoke("DisableTutorial", 15);
    }

    private void DisableTutorial()
    {
        gameObject.SetActive(false);

    }
}
