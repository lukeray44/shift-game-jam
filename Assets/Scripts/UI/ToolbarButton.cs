using UnityEngine;
using UnityEngine.UI;

public class ToolbarButton : CoolButton
{
    public Image Icon;

    public BuildingData Data;

    public CanvasGroup Alpha;

    public CanvasGroup Glow;

    public bool IsGlowing;

    public Transform ImageRoot;

    public void Load(BuildingData toPlace)
    {
        Data = toPlace;
        SetSprite(Data.Icon);
        Icon.color = toPlace.AccentColor;
    }
    public void SetSprite(Sprite icon)
    {
        Vector3 size = Icon.rectTransform.sizeDelta;
        Icon.sprite = icon;
        Icon.SetNativeSize();

        float scalar = Mathf.Min(size.x / Icon.rectTransform.sizeDelta.x, size.y / Icon.rectTransform.sizeDelta.y);
        Icon.transform.localScale = Vector3.one * scalar;
    }

    void Update()
    {
        base.Update();

        float t = IsGlowing ? Mathf.Sin(Time.time * 4) * 0.5f + 0.5f : 0;

        Glow.alpha = t * 0.6f;
        ImageRoot.transform.localScale = Mathf.Lerp(1, 1.3f, t) * Vector3.one;

    }

    public override void OnHover()
    {
        base.OnHover();
        IsGlowing = false;
    }
}
