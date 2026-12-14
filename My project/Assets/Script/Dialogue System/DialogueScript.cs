using System.Collections;
using TMPro;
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
    [SerializeField] GameObject itemSpritePivot;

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
            StartCoroutine(routine: StepThroughDialogueData(dialogueObject));
            GameEventsManager.instance.dialogueEvents.StartingDialogue(dialogueObject);
        }    
    }

    /*//Skips Dialogue on button press.
    private IEnumerator StepThroughDialogue(DialogueObject dialogueObject)
    {
        foreach (string dialogue in dialogueObject.Dialogue)
        {
            yield return typeWriterEffect.Run(dialogue, textLabel);
            yield return new WaitUntil(() => _IAPickup.IsPressed());

        }
        CloseDialogueBox(dialogueObject);
    }*/

    private IEnumerator StepThroughDialogueData(DialogueObject dialogueDataObject)
    {
        foreach (DialogueData data in dialogueDataObject.Data)
        {
            HandleSprite(data);
            yield return typeWriterEffect.Run(data.dialogue, textLabel);
            yield return new WaitUntil(() => _IAPickup.IsPressed());

        }
        CloseDialogueBox(dialogueDataObject);
    }

    private void HandleSprite(DialogueData dialogueData)
    {    
        //If the sprite action is delete sprite
        if(dialogueData.spriteAction == SpriteAction.DeleteSprite)
        {
            Destroy(currentSpritePrefab);
            currentSpritePrefab = null;
            return;
        }

        //if sprite prefab is not there then return
        if (dialogueData.spritePrefab == null)
        {
            return;
        }

        //if there is a old sprite delete old one
        if (currentSpritePrefab != null)
        {
            Destroy(currentSpritePrefab);
            currentSpritePrefab = null;
        }

        //spawn new sprite
        currentSpritePrefab = Instantiate(dialogueData.spritePrefab, itemSpritePivot.transform);
    }

    //Closes Dialogue Box.
    private void CloseDialogueBox(DialogueObject dialogueObject)
    {
        IsOpen = false;
        dialogueBox.SetActive(false);
        textLabel.text = string.Empty;
        cooldownTimer = cooldown;

        Destroy(currentSpritePrefab);
        currentSpritePrefab = null;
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
