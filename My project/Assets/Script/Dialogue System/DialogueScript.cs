using System.Collections;
using TMPro;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using static TypeWriterEffect;

public class DialogueScript : MonoBehaviour
{

    //public TextMeshProUGUI textComponent;
    public TMP_Text textLabel;
    [SerializeField] private GameObject dialogueBox;

    public bool IsOpen { get; private set; }

    private TypeWriterEffect typeWriterEffect;
    private InputAction _IAPickup;

    [SerializeField] float cooldown = 0;
    float cooldownTimer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created.
    void Start()
    {
        //Referencing press-able buttons from Input system.
        _IAPickup = InputSystem.actions.FindAction("Interact");

        //Checking if string is empty, if dialogue box is closed and to use the typerwriter effect.
        textLabel.text = string.Empty;
        typeWriterEffect = GetComponent<TypeWriterEffect>();
        CloseDialogueBox();
    }

    //Opens Dialogue box.
    public void ShowDialogue(DialogueObject dialogueObject)
    {
        Debug.Log("ShowDialogue called, cooldownTimer = " + cooldownTimer);
        if (!IsOpen && cooldownTimer <= 1)
        {
            IsOpen = true;
            Debug.Log("Dialogue Opened");
            dialogueBox.SetActive(true);
            StartCoroutine(routine: StepThroughDialogue(dialogueObject));
        }    
    }

    //Skips Dialogue on button press.
    private IEnumerator StepThroughDialogue(DialogueObject dialogueObject)
    {
        foreach (string dialogue in dialogueObject.Dialogue)
        {
            yield return typeWriterEffect.Run(dialogue, textLabel);
            yield return new WaitUntil(() => _IAPickup.IsPressed());

        }
        CloseDialogueBox();
    }

    //Closes Dialogue Box.
    private void CloseDialogueBox()
    {
        IsOpen = false;
        Debug.Log("Dialogue Closed");
        dialogueBox.SetActive(false);
        textLabel.text = string.Empty;
        cooldownTimer = cooldown;
    }

    // Update is called once per frame
    void Update()
    {
        if (cooldownTimer >= 0)
        {
            cooldownTimer -= Time.deltaTime;
        }
    }
}
