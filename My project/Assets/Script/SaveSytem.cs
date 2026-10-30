using System;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class SaveSytem : MonoBehaviour
{
    /*private void Update()
    {
        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            Debug.Log("saved");
            SaveGame();
        }
        if (Keyboard.current.yKey.wasPressedThisFrame)
        {
            LoadGame();
            Debug.Log("loaded");
        }
    }

    private void SaveGame()
    {
        Movement.SaveObject saveObject = Movement.Instance.Save();
        string json = JsonUtility.ToJson(saveObject);
        File.WriteAllText(Application.dataPath + "/Saves/saveFile.sav", json);
    }

    private void LoadGame()
    {
        string json = File.ReadAllText(Application.dataPath + "/Saves/saveFile.sav");
        Movement.SaveObject saveObject = JsonUtility.FromJson<Movement.SaveObject>(json);
        Movement.Instance.Load(saveObject);
    }*/
}
