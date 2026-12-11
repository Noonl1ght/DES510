using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
public class LoadGameScene : MonoBehaviour
{
    [SerializeField] int sceneIndex;
    ScreenTransition screenTransition;

    private void Start()
    {
        screenTransition = FindAnyObjectByType<ScreenTransition>();
    }
    public void StartNewGame()
    {
        screenTransition.TransitionOut();
        Invoke("LoadGame", 3);
    }
     private void LoadGame()
    {
        SceneManager.LoadScene(sceneIndex);

    }
}
