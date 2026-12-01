using UnityEngine;


[CreateAssetMenu(menuName = "Building")]
public class BuildingData : ScriptableObject
{
    public string DisplayName;

    [TextArea(3, 5)]
    public string Tooltip;
    public float Cost;
    public Building Prefab;

    public Color AccentColor = Color.white;

    public AudioClip[] Placed;
    public float SFXVolume = 1f;

    public Sprite Icon;

    public bool DragPlace;
}
