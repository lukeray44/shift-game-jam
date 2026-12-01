using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(menuName = "Item List")]
public class ItemList : ScriptableObject
{
    public ItemType[] Types;


    [OnInspectorInit, Button]
    void setIDs()
    {
        for (int i = 0; i < Types.Length; i++)
        {
            Types[i].ID = i;
        }
    }
}

[System.Serializable]
public class ItemType
{
    public int ID;
    public Sprite sprite;
    public Sprite face;
    public SymmetryType symmetry;

}

public enum SymmetryType
{
    NoSymmetry = 4,
    OneSymetry = 2,
    FullSymetry = 1
}