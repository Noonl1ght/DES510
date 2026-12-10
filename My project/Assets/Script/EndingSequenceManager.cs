using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;
using FMODUnity;

public class EndingTransitionTrigger : MonoBehaviour
{
    //probably keep track of audio stuff
    //Animation
    //Ending Cutscene sequence
    //End credit scene

    bool HasPlayed;
    [SerializeField] Image screenTransition;

    [Header("Config")]
    [SerializeField] int endSceneIndex;
    [SerializeField] float fadeTime = 3f;
    [SerializeField] float transitionTime = 3f;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Transition();
        }

        //forcing player to move right
        //stop camera
    }

    void Transition()
    {
        if (!HasPlayed)
        {
            FMODUnity.RuntimeManager.PlayOneShot("event:/EndingSound");
            HasPlayed = true;
            StartCoroutine(PlayFadeOut(0, 1, fadeTime));
        }
    }


    private IEnumerator PlayFadeOut(float startingAlpha, float targetAlpha, float fadeTime)
    {
        float elapsedTime = 0;
        while (elapsedTime < fadeTime)
        {
            float _alpha = Mathf.Lerp(startingAlpha, targetAlpha, elapsedTime / fadeTime);

            screenTransition.color = SetAlpha(screenTransition.color, _alpha);

            elapsedTime += Time.deltaTime;
            yield return null;
        }
        screenTransition.color = new Color(1, 1, 1, 1);

        yield return new WaitForSeconds(transitionTime);
        LoadEndScreen();

        yield return null;
    }

    private void LoadEndScreen()
    {
        SceneManager.LoadScene(endSceneIndex);
    }

    private Color SetAlpha(Color inColor, float alpha)
    {
        Color outColor = inColor;
        outColor.a = alpha;
        return outColor;
    }
}
