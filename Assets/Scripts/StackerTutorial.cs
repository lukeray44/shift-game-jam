using System.Collections.Generic;
using UnityEngine;

public class StackerTutorial : MonoBehaviour
{
    public stacker stacker;

    public BuildingData Stacker;

    public TutorialPanel Panel;
    public Toolbar toolbar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Panel.gameObject.SetActive(false);
        if (LevelMeta.main.HasSeenTutorial) return;

        // stacker.gameObject.SetActive(true);

        // BuildingManager.main.AddBuilding(stacker.Building);
        // LevelManager.main.Money -= Stacker.Cost;

        Coroutines.RunCoroutine(Seq().CancelWith(gameObject)); 
         
    }

    public IEnumerator<float> Seq()
    {
        yield return -1; 
        yield return -1;
        yield return -1;

        yield return Coroutines.WaitForSeconds(1.5f);

        Panel.Show();
         toolbar.GetBuildingButton(Stacker).IsGlowing = true;

        BuildingManager.main.OnBuildingAdd += a =>
        {
            if ((a as Building).MainSimulator is global::stacker s) stacker = s;
        };
        yield return Coroutines.WaitUntil(() => stacker.ActivatedThisTick); 

        Panel.Hide();
        LevelMeta.main.FinishTutorial();
        stacker.Building.CantDestroy = false;
    }
}
