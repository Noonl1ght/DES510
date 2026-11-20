using UnityEngine;
using System.Collections;
using TMPro;
using FMODUnity;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;

public class TypeWriterEffect : MonoBehaviour
{
    //Text print speed.
    [SerializeField] private float typeWriterSpeed = 50f;
    [SerializeField] private bool isPlayingAudio;
    FMOD.Studio.EventInstance beepSpeech;
    //[SerializeField] int beepSpacing = 6;
    [Range(1,12)]
    [SerializeField] private int freqLevel = 5;
    


    void Start()
    {

    }

    private void PlayBeepSound(int charIndex)
    {
      

        if (charIndex % freqLevel == 0)
        {
            //beepSpeech.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
            //beepSpeech.release();
            beepSpeech = FMODUnity.RuntimeManager.CreateInstance("event:/SpeakBeep 2");
            beepSpeech.start();
            beepSpeech.release(); // Auto release the instance after it has finished playing            
            //Debug.Log("Beep start, char index :" + charIndex);

        }
    }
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
            PlayBeepSound(charIndex);
            t += Time.deltaTime * typeWriterSpeed;
            charIndex = Mathf.FloorToInt(t);
            charIndex = Mathf.Clamp(value: charIndex, min: 0, max: textToType.Length);
            //beepSpeech.start();


            textLabel.text = textToType.Substring(startIndex: 0, length: charIndex);

            yield return null;
        }

        textLabel.text = textToType;
    }
}
