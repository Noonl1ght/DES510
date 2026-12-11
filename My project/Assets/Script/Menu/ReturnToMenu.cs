using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnToMenu : MonoBehaviour
{
    [SerializeField] int menuSceneIndex = 0;

    public void Return()
    {
        SceneManager.LoadScene(menuSceneIndex);
        Time.timeScale = 1;
    }
}
