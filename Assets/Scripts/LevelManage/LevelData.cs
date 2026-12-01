
using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(menuName = "Level Data")]
public class LevelData : ScriptableObject
{
    public string LevelName;
    public string SceneName;
    public float Money;
    public float ThreeStarsMoney;
    public float OneStarsMoney;

    public ItemByRows Target;

    [Button]
    public void SetTwoStars(float two)
    {
        OneStarsMoney = 2 * two - ThreeStarsMoney;
    }

     [Button]
    public void ReduceBudget()
    {
        float reduceBy = OneStarsMoney - 50;
       AddToBudget(-reduceBy);
    }

    [Button]
    public void AddToBudget(float add)
    {
         Money += add;
        ThreeStarsMoney += add;
        OneStarsMoney += add;
    }

    public Texture2D LevelScreenshot; 

    public float GetMoneyTarget(int number)
    {
        return Mathf.RoundToInt(Mathf.Lerp(OneStarsMoney, ThreeStarsMoney, number / 2f));
    }
}
