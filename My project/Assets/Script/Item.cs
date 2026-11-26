using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class Item : MonoBehaviour 
{
    [Header("References")]
    [SerializeField] Image image;
    [SerializeField] Button button;

    public void Initialize(string invenotryId, Item item, Action<string> removeItemAction)
    {
       // image.sprite = item.icon;
        button.onClick.AddListener(() => removeItemAction.Invoke(invenotryId));

        /*void OnDestory()
        {
            button.onClick.RemoveAllListeners();
        }*/
    }
}
