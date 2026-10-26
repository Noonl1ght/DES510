using UnityEngine;
using System.Collections;
using TMPro;
using System.Runtime.CompilerServices;

public class TypeWriterEffect : MonoBehaviour
{
    //Text print speed.
    [SerializeField] private float typeWriterSpeed = 50f;

    //returning Text data.
    public Coroutine Run(string textToType, TMP_Text textLabel)
    {
        return StartCoroutine(routine: TypeText(textToType, textLabel));
    }

    //Length of sentences ar calculated for gradual type speed.
    private IEnumerator TypeText(string textToType, TMP_Text textLabel)
    {

        textLabel.text = string.Empty;

        float t = 0;
        int charIndex = 0;

        while (charIndex < textToType.Length)
        {
            t += Time.deltaTime * typeWriterSpeed;
            charIndex = Mathf.FloorToInt(t);
            charIndex = Mathf.Clamp(value: charIndex, min: 0, max: textToType.Length);

            textLabel.text = textToType.Substring(startIndex: 0, length: charIndex);

            yield return null;
        }

        textLabel.text = textToType;
    }
}
