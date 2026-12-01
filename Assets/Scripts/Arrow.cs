using Sirenix.OdinInspector;
using UnityEngine;

public class Arrow : MonoBehaviour
{
    public LineRenderer Line;

    public Arrow Match;
    [Button]
    void setRadius(float radius)
    {
        Radius = radius;
    }
    [Button]
    public void SetColor(Color c)
    {
        Line.startColor = Line.endColor = Back.color = Front.color = c;
    }
    public float Radius
    {
        set
        {
            Line.startWidth = Line.endWidth = value;
            Back.transform.localScale = Front.transform.localScale = Vector3.one * value;
        }
        get
        {
            return Back.transform.localScale.x;
        }
    }

    public SpriteRenderer Back, Front;


    public void SetPositions(params Vector3[] positions)
    {
        if (Match != null) Match.SetPositions(positions);
        Line.positionCount = positions.Length;
        Line.SetPositions(positions);
        Back.transform.position = positions[0];
        Front.transform.position = positions[positions.Length - 1];
    }
}
