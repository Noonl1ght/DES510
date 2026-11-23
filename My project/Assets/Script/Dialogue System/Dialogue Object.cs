using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
[System.Serializable]
[CreateAssetMenu(menuName = "Dialogue/DialogueObject")]
public class DialogueObject : ScriptableObject
{
    [SerializeField] private List<DialogueData> data;
    public List<DialogueData> Data => data;
}
