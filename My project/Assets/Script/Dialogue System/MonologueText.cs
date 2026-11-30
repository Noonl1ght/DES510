using TMPro;
using UnityEngine;
using System.Collections;
using UnityEngine.Splines.Interpolators;

public class MonologueText : MonoBehaviour
{
    //FadeIn or animation
    //Start typewriter
    //fade out after some distance or trigger

    [SerializeField] TMP_Text textLabel;
    string dialogue;
    [SerializeField] float fadeInTime = 1;
    [SerializeField] float fadeOutTime = 1.5f;
    [SerializeField] TypeWriterEffect typeWriterEffect;

    private void Awake()
    {
        typeWriterEffect = GetComponent<TypeWriterEffect>();
        textLabel = GetComponent<TMP_Text>();
        textLabel.alpha = 0;
        dialogue = textLabel.text;
    }
    public Coroutine FadeInDialogue()
    {
        StartCoroutine(FadeAlpha(0, 1, fadeInTime));
        return typeWriterEffect.Run(dialogue, textLabel);
    }

    public void FadeOutDialogue()
    {
        StartCoroutine(FadeAlpha(1, 0, fadeOutTime));
        StartCoroutine(WaitForFadeOut());
    }

    private IEnumerator FadeAlpha(float startingAlpha, float targetAlpha, float fadeTime)
    {
        float elapsedTime = 0;

        while(elapsedTime  < fadeTime)
        {
            textLabel.alpha = Mathf.Lerp(startingAlpha, targetAlpha, elapsedTime/fadeTime);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        textLabel.alpha = targetAlpha;
        yield return null;
    }

    private IEnumerator WaitForFadeOut()
    {
        yield return new WaitForSeconds(fadeOutTime);
        this.gameObject.SetActive(false);
    }
}
