using UnityEngine;


[CreateAssetMenu(fileName = "NewItemData", menuName = "Data/Item", order = 1)]
public class ItemData : ScriptableObject
{
    public string itemName;
    public Sprite itemIcon;
}
