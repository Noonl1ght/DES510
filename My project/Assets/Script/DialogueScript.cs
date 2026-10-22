using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using System.Collections;

public class DialogueScript : MonoBehaviour
{

    public TextMeshProUGUI textComponent;
    public string[] lines;
    public float textSpeed;
    private int index;
    private InputAction _IAPickup;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Referencing press-able buttons from Input system
        _IAPickup = InputSystem.actions.FindAction("Interact");

        //Emptying String on Startup
        textComponent.text = string.Empty;
        StartDialogue();
    }

    // Update is called once per frame
    void Update()
    {
        //On button press go to next line or close the dialogue box
        if (_IAPickup.IsPressed())
        {
            if(textComponent.text == lines[index])
            {
                NextLine();
            }
        }
        else
        {
            StopAllCoroutines();
            textComponent.text = lines[index];
        }
    }

    //Initiate Dialogue box
    void StartDialogue()
    {
        index = 0;
        StartCoroutine(TypeLine());
    }

    //Line speed
    IEnumerator TypeLine()
    {
        foreach (char c in lines[index].ToCharArray())
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
    }

    //Skip to next line
    void NextLine()
    {
        if (index < lines.Length - 1)
        {
            index++;
            textComponent.text = string.Empty;
            StartCoroutine(TypeLine());
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
