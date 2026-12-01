using Sirenix.OdinInspector;
using UnityEngine;

public class Bulger : MonoBehaviour
{
    public SpriteRenderer sr;

    void Awake()
    {
        sr.CopyAndReturn();
    }

    public void ApplyMaterial(Item i)
    {
        foreach (var c in i.Elements)
        {
            c.sr.sharedMaterial = sr.sharedMaterial;
            c.faceSR.sharedMaterial = sr.sharedMaterial;
        }
    }


    const float MaxBulge = 0.9f;

    public Transform EndHeight;
    public float Dist;
    public bool Invert;

    [OnValueChanged("EditorCompletion"), Range(0, 1f)]
    public float T;
    void EditorCompletion()
    {
        SetCompletion(T);
    }
    public void SetCompletion(float t)
    {
        float distPercentage = Invert ? ( 1 - t) : t;
        float DistToEnd = (1 - distPercentage) * Mathf.Abs(Dist);
        float disappear = Mathf.Clamp01(DistToEnd / 2f);
        sr.sharedMaterial.SetFloat("_Bulge", Mathf.Lerp(0, MaxBulge, distPercentage) * disappear);
        sr.sharedMaterial.SetFloat("_WorldY", Mathf.Lerp(EndHeight.position.y, EndHeight.position.y + Dist, 1 - distPercentage));
    }
}
