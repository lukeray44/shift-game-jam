using UnityEngine;

public class TutorialPanel : UIPanel
{
    public CanvasGroup Alpha;

    public AudioClip AppearSFX, DisappearSFX;
    public override void OnClick()
    {
        base.OnClick();
        Hide();
    }
    void Start()
    {
        if (gameObject.activeSelf) visible = true;
        base.Start();
    }
    public void Show()
    {
        if (visible) return;
        gameObject.SetActive(true);
        Alpha.alpha = 0.5f;

        transform.localScale *= 0.8f;
        transform.LeanScale(transform.localScale / 0.8f, 0.1f).setEaseOutCubic();
        Alpha.LeanAlpha(1, 0.1f).setEaseOutCubic();

        Sound.Play(AppearSFX);

        visible = true;
    }

    bool visible
    {
        get
        {
            return gameObject.activeSelf;
        }
        set
        {
            gameObject.SetActive(value);
        }
    }
    public void Hide()
    {
        if (!visible) return;
        visible = false;
        Sound.Play(DisappearSFX);
        transform.LeanScale(transform.localScale * 0.8f, 0.1f).setEaseInCubic();
        Alpha.LeanAlpha(0, 0.1f).setEaseInCubic().setOnComplete(() => gameObject.SetActive(false));
    }
}
