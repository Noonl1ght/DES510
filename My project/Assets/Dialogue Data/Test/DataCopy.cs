using NUnit.Framework;
using System.Collections.Generic;
using System.Collections;
using UnityEditor;
using UnityEngine;
using System.Linq;

public class DataCopy : MonoBehaviour
{
    [SerializeField] List<DialogueObject> dialogues;

    /*
    private void Start()
    {
        dialogues = FindAllScriptableObjectsOfType<DialogueObject>("t:DialogueObject", "Assets/Dialogue Data");
        foreach (DialogueObject dialogue in dialogues)
        {
            int counter = 0;
            dialogue.data = new List<DialogueData>();
            foreach (string line in dialogue.Dialogue)
            {
                dialogue.data.Add(new DialogueData());
                dialogue.data[counter].dialogue = line;
                counter++;
            }
            EditorUtility.SetDirty(dialogue);
        }
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

    }

    public static List<T> FindAllScriptableObjectsOfType<T>(string filter, string folder = "Assets")
            where T : ScriptableObject
    {
        return AssetDatabase.FindAssets(filter, new[] { folder })
            .Select(guid => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid)))
            .ToList();
    }
    */
}
