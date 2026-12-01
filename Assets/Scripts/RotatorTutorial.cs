using System.Collections.Generic;
using UnityEngine;

public class RotatorTutorial : MonoBehaviour
{
    public BuildingData rotator;

    public TutorialPanel Panel;
    public Toolbar Toolbar;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Panel.gameObject.SetActive(false);
        if (LevelMeta.main.HasSeenTutorial) return;

        Coroutines.RunCoroutine(Seq().CancelWith(gameObject));

    }

    public IEnumerator<float> Seq()
    {
        yield return -1;
        yield return -1;
        yield return -1;

        yield return Coroutines.WaitForSeconds(1.5f);

        Panel.Show();
        var toolbar = Toolbar.GetBuildingButton(rotator); ;
        toolbar.IsGlowing = true;

        yield return Coroutines.WaitUntil(() => !toolbar.IsGlowing);
        LevelMeta.main.FinishTutorial();
        Panel.Hide();
    }
}
