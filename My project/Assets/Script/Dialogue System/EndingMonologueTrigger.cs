using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class EndingMonologueTrigger : MonoBehaviour
{
    [SerializeField] List<MonologueText> dialogues;
    [SerializeField] EndingMonologueTrigger previousTrigger;
    [SerializeField] float timeBetweenDialogue = 2f;
    bool triggered;

    private void Awake()
    {
        dialogues = new List<MonologueText>(GetComponentsInChildren<MonologueText>());
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (triggered)
            return;
            
        triggered = true;
        StartCoroutine(RunDialogues());

        if(previousTrigger != null)
            previousTrigger.RemoveDialogues();
    }

    //if the player walk backward out of collider the text just disappear smh
    public void RemoveDialogues()
    {
        foreach (MonologueText text in dialogues)
        {
            text.FadeOutDialogue();
        }
        this.gameObject.SetActive(false);
    }

    private IEnumerator RunDialogues()
    {
        foreach(MonologueText text in dialogues)
        {
            yield return text.FadeInDialogue();
            yield return new WaitForSeconds(timeBetweenDialogue);
        }      
    }
}
