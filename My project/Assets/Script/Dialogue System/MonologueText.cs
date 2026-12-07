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
    [SerializeField] SpriteRenderer backDrop;
    string dialogue;
    [SerializeField] float fadeInTime = 1;
    [SerializeField] float fadeOutTime = 1.5f;
    [SerializeField] EndSpeak typeWriterEffect;

    float _backDropMaxAlpha;

    private void Awake()
    {
        typeWriterEffect = GetComponent<EndSpeak>();
        textLabel = GetComponent<TMP_Text>();
        backDrop = GetComponentInChildren<SpriteRenderer>();
        _backDropMaxAlpha = backDrop.color.a;

        textLabel.alpha = 0;
        backDrop.color = SetAlpha(backDrop.color, 0);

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
            float _alpha = Mathf.Lerp(startingAlpha, targetAlpha, elapsedTime / fadeTime);
            float _backDropAlpha = _alpha * _backDropMaxAlpha;

            textLabel.alpha = _alpha;
            backDrop.color = SetAlpha(backDrop.color, _backDropAlpha);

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

    private Color SetAlpha(Color inColor, float alpha)
    {
        Color outColor = inColor;
        outColor.a = alpha;
        return outColor;
    }
}
