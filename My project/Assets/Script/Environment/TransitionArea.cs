using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;


public class TransitionArea : MonoBehaviour
{
    bool HasPlayed;
    [SerializeField] ScreenTransition screenTransition;

    [Header("Config")]
    [SerializeField] int sceneIndex;
    [SerializeField] float sceneTransitionTime = 1.5f;

    private void Awake()
    {
        screenTransition = FindAnyObjectByType<ScreenTransition>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Transition();
        }
    }

    void Transition()
    {
        if (!HasPlayed)
        {
            HasPlayed = true;
            screenTransition.TransitionOut();
            StartCoroutine(WaitForEffects());
        }
    }

    private IEnumerator WaitForEffects()
    {
        yield return new WaitForSeconds(sceneTransitionTime);
        SceneManager.LoadScene(sceneIndex);
    }
}
