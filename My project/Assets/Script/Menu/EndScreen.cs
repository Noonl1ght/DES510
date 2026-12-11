using UnityEngine;
using UnityEngine.SceneManagement;

public class EndScreen : MonoBehaviour
{
    ScreenTransition screenTransition;

    void Start()
    {
        screenTransition = FindAnyObjectByType<ScreenTransition>();
    }
    public void OnClickQuit()
    {
        screenTransition.TransitionOut();
        Invoke("LoadScene", 3);
    }

    void LoadScene()
    {
        SceneManager.LoadScene(0);
    }

}
