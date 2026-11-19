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

    private GameObject currentSpritePrefab;
    [SerializeField] bool useNewDialogueData = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created.
    void Start()
    {
        //Referencing press-able buttons from Input system.
        _IAPickup = InputSystem.actions.FindAction("Interact");

        //Checking if string is empty, if dialogue box is closed and to use the typerwriter effect.
        textLabel.text = string.Empty;
        typeWriterEffect = GetComponent<TypeWriterEffect>();
        CloseDialogueBox(null);
    }

    //Opens Dialogue box.
    public void ShowDialogue(DialogueObject dialogueObject)
    {
        if (!IsOpen && cooldownTimer <= 1)
        {
            IsOpen = true;
            dialogueBox.SetActive(true);
            if (useNewDialogueData) //Test new dialogue data script is here
            {
                StartCoroutine(routine: StepThroughDialogueData(dialogueObject));
            }
            else
            {
                StartCoroutine(routine: StepThroughDialogue(dialogueObject));
            }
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
        CloseDialogueBox(dialogueObject);
    }

    private IEnumerator StepThroughDialogueData(DialogueObject dialogueDataObject)
    {
        foreach (DialogueData data in dialogueDataObject.data)
        {
            HandleSprite(data);
            yield return typeWriterEffect.Run(data.dialogue, textLabel);
            yield return new WaitUntil(() => _IAPickup.IsPressed());

        }
        CloseDialogueBox(dialogueDataObject);
    }

    private void HandleSprite(DialogueData dialogueData)
    {
        if (dialogueData.removeSprite)
        {
            Destroy(currentSpritePrefab);
            currentSpritePrefab = null;
        }
        if (dialogueData.createSprite)
        {
            currentSpritePrefab = Instantiate(dialogueData.spritePrefab, this.transform);
        }
    }

    //Closes Dialogue Box.
    private void CloseDialogueBox(DialogueObject dialogueObject)
    {
        IsOpen = false;
        dialogueBox.SetActive(false);
        textLabel.text = string.Empty;
        cooldownTimer = cooldown;

        GameEventsManager.instance.dialogueEvents.FinishedDialogue(dialogueObject);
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
