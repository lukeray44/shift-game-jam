using System.Collections.Generic;
using UnityEngine;

public class Tutorial : MonoBehaviour
{
    public OutputChute[] Chutes;

    public TutorialPanel[] Panels;
    int index = -1;

    public ItemByRows SmileyHead;

    public BuildingData Conveyor, Painter, Launcher;

    public Toolbar Toolbar;
    public BuildingInterface Building;

    public GameObject DestroyPrompt;

    public HUD HUD;


    void HideNext()
    {
        if (index != -1) Panels[index].Hide();
    }
    void ShowNext()
    {
        index++;

        Panels[index].Show();
    }

    void IncrementPanel()
    {
        float delay = 0.01f;
        if (index != -1)
        {
            HideNext();
            delay += 0.2f;
        }

        TimeKeeper.AddTimer(delay).OnTimerEnd += () => ShowNext();
    }

    float dist = 10;
    void HideChute(OutputChute c)
    {
        c.gameObject.SetActive(true);
        c.transform.position += Vector3.down * dist;
    }

    void AnimateChute(OutputChute c, bool hide = false)
    {
        
        c.transform.LeanMove(c.transform.position + Vector3.up * dist * (hide ? -1 : 1), 1).setEaseOutCubic().setOnComplete(() =>
        {
            if (!hide) BuildingManager.main.AddBuilding(c.Building);
        });
        if (hide) BuildingManager.main.RemoveBuilding(c.Building);
    }
    void Awake()
    {
        foreach (var t in Panels)
        {
            t.gameObject.SetActive(false);
        }

    }
    ItemComposite[] rotations;
    void Start()
    {

        bool beaten = LevelMeta.main.HasSeenTutorial;

        if (beaten)
        {
            HideChute(Chutes[0]);
            HideChute(Chutes[1]);
            BuildingManager.main.AddBuilding(Chutes[2].Building);
            return;
        }

        Chutes[0].gameObject.SetActive(true);



        ItemComposite Get(int rot)
        {
            ItemComposite composite = ItemManager.main.GetStateStructure(SmileyHead);
            if (rot != 0) composite.Rotate(rot);
            return composite;
        }

        rotations = new ItemComposite[4];
        rotations[0] = Get(0);
        rotations[1] = Get(1);
        rotations[2] = Get(2);
        rotations[3] = Get(3);

        Toolbar.HideButtons(Conveyor);
        Toolbar.Hide();


        BuildingManager.main.AddBuilding(Chutes[0].Building);
        HideChute(Chutes[1]);
        HideChute(Chutes[2]);
        Coroutines.RunCoroutine(TutorialSeq().CancelWith(gameObject));

        foreach (var c in Chutes)
        {
            c.OnItemEntered += incremementOnEnter;
        }

        HUD.HideMoneyAndQuota();

        DestroyPrompt.gameObject.SetActive(false);
    }

    bool check(Item i)
    {
        
        foreach (var r in rotations)
        {
            if (r == i.state) return true;
        }
        return false;
    }

    int counter;

    bool anything; 

    void incremementOnEnter(Item i)
    {
        if (anything || check(i)) counter++;

    }

    float waitForCounter(int i)
    {
        counter = 0;
        return Coroutines.WaitUntil(() =>
        {
            return counter >= 3;
        });
    }

    public IEnumerator<float> TutorialSeq()
    {
        yield return -1;
        yield return -1;
        yield return -1;
        yield return Coroutines.WaitForSeconds(1.5f);


        // Place conveyors
        IncrementPanel();

        yield return Coroutines.WaitForSeconds(0.2f);

        Toolbar.Show();


        Toolbar.GetBuildingButton(Conveyor).IsGlowing = true;

        bool placed = false;
        Building.OnPlace += a => placed = true;
        yield return Coroutines.WaitUntil(() => placed);
        yield return Coroutines.WaitForSeconds(1f);
        // Delivery
        IncrementPanel();

        anything = true;
        yield return waitForCounter(5);
        anything = false;

        if (Building.CurrentlyPlacing != null)
        {
            // Deselect
            IncrementPanel();
            yield return Coroutines.WaitForSeconds(0.5f);
            yield return Coroutines.WaitUntil(() => Building.Placing == null);
        } else
        {
            HideNext();
            index++;
        }

        // Destroy
        HUD.ShowMoney();
        yield return Coroutines.WaitForSeconds(0.2f);

        bool destroyed = false;
        Building.OnDestroy += b => destroyed = true;
        DestroyPrompt.gameObject.SetActive(true);
        IncrementPanel();
        yield return Coroutines.WaitUntil(() => destroyed);
        yield return Coroutines.WaitForSeconds(1f);

        // paint
        Toolbar.ShowButton(Painter);
        IncrementPanel();
        yield return waitForCounter(5);

        HideNext();
        yield return Coroutines.WaitForSeconds(0.4f);

        AnimateChute(Chutes[0], true);
        AnimateChute(Chutes[1], false);

        yield return Coroutines.WaitForSeconds(2);

        // Launcher + Rotate
        ShowNext();
        anything = true;
        Toolbar.ShowButton(Launcher);
        yield return waitForCounter(5);

        HideNext();
        yield return Coroutines.WaitForSeconds(0.4f);

        AnimateChute(Chutes[1], true);
        AnimateChute(Chutes[2], false);

        yield return Coroutines.WaitForSeconds(2);

        // Win
        HUD.ShowQuota();
        LevelMeta.main.FinishTutorial();
        yield return Coroutines.WaitForSeconds(0.5f);
        ShowNext(); // win

        anything = false;
        bool bad = false;
        Chutes[2].OnItemEntered += i =>
        {
            if (bad) return;
            if (!check(i))
            {
                bad = true;

                IncrementPanel();
            }
        };

        LevelManager.main.HideHUD += () => HideNext();




    }

}
