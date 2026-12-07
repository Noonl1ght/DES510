using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
public class LoadGameScene : MonoBehaviour
{
    [SerializeField] int sceneIndex; 
    public void LoadScene()
    {
        SceneManager.LoadScene(sceneIndex);
    }
}
