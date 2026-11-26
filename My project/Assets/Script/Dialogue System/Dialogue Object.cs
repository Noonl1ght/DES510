using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
[System.Serializable]
[CreateAssetMenu(menuName = "Dialogue/DialogueObject", order = 1)]
public class DialogueObject : ScriptableObject
{
    [SerializeField] private List<DialogueData> data;
    public List<DialogueData> Data => data;
    public string id;
    public Sprite icon;
    public GameObject prefab;
}
