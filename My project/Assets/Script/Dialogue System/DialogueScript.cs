using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using static TypeWriterEffect;

public class DialogueScript : MonoBehaviour
{

    //public TextMeshProUGUI textComponent;
    public TMP_Text textLabel;
    [SerializeField] private DialogueObject testDialogue;
    [SerializeField] private GameObject dialogueBox;

    private TypeWriterEffect typeWriterEffect;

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
        textLabel.text = string.Empty;
        typeWriterEffect = GetComponent<TypeWriterEffect>();
        CloseDialogueBox();
        ShowDialogue(testDialogue);
        //StartDialogue();
    }

    public void ShowDialogue(DialogueObject dialogueObject)
    {
        dialogueBox.SetActive(true);
        StartCoroutine(routine: StepThroughDialogue(dialogueObject));

    }

    private IEnumerator StepThroughDialogue(DialogueObject dialogueObject)
    {
        foreach (string dialogue in dialogueObject.Dialogue)
        {
            yield return typeWriterEffect.Run(dialogue, textLabel);
            yield return new WaitUntil(() => _IAPickup.IsPressed());
        }
        CloseDialogueBox();
    }

    private void CloseDialogueBox()
    {
        dialogueBox.SetActive(false);
        textLabel.text = string.Empty;
    }

// Update is called once per frame
void Update()
    {
        //On button press go to next line or close the dialogue box
        /*if (_IAPickup.IsPressed())
        {
            if (textComponent.text == lines[index])
            {
                NextLine();
            }
        }
        else
        {
            StopAllCoroutines();
            textComponent.text = lines[index];
        }*/
    }

    //Initiate Dialogue box
    /*void StartDialogue()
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
    }*/
}
