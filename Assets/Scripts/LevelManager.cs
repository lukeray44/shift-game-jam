using System;
using Sirenix.OdinInspector;
using UnityEngine;

public class LevelManager : Singleton<LevelManager>
{
    public int Level;
    public LevelData LevelData;

    public InputChute[] Inputs;
    public OutputChute Output;

    [HideInInspector]
    public ItemByRows Target;
    public int Quota = 20;

    public float Money;

    int current = 0;
    public ItemComposite target;

    public ItemComposite[] rotations;
    public BuildingInterface Building;

    public Action HideHUD;

    float startSimulationSpeed;
    public MusicPlayer Player;
    public LevelSuccess WinScreen;

    void Start()
    {
        Target = LevelMeta.main.CurData.Target;
        target = ItemManager.main.GetStateStructure(Target);

        rotations = new ItemComposite[4];

        rotations[0] = target;
        
        ItemComposite getRot(int rot)
        {
            ItemComposite i = ItemManager.main.GetStateStructure(Target);
            i.Rotate(rot);
            return i;
        }

        rotations[1] = getRot(1);
        rotations[2] = getRot(2);
        rotations[3] = getRot(3);

        Output.OnItemEntered += ItemGot;
        Output.ShowPreview(target);

        Building.OnPlace += a => ChangeMoney(-a.Cost);
        Building.OnDestroy += a => ChangeMoney(a.Data.Cost);
        Building.OnDestroy += a => ItemGot(null);

        Level = LevelMeta.main.Cur;
        LevelData = LevelMeta.main.CurData;
        Money = LevelData.Money;

        TimeKeeper.AddTimer(0.1f).OnTimerEnd += () => CutoutTransition.main.TransitionIn(Vector3.zero, 1);

        OnMoneyChanged?.Invoke(Money);
        OnQuotaChange?.Invoke(Quota);

        startSimulationSpeed = SimulationManager.main.SimulationTickPeriod;
        
    }


    public Action<float> OnMoneyChanged;
    public Action<int> OnQuotaChange;

    public void ChangeMoney(float money)
    {
        Money += money;
        OnMoneyChanged?.Invoke(Money);
    }



    private void ItemGot(Item item)
    {
        bool matches()
        {
            int r = 0;
            foreach (ItemComposite c in rotations)
            {
                
                r++;
                if (c == item.state) return true;
            }
            return false;
        }
        
        if (item != null && matches())
        {
            current++;
            Output.Success();
            if (current == 3)
            {
                SetSpeedUp();
            }

            if (current == Quota)
            {
                Win();
            }
        }
        else
        {
           if (item != null) Output.Failed();
            if (current != 0) CancelSpeedUp();
            current = 0;
        }
        OnQuotaChange?.Invoke(Quota - current);
    }

    Timer t;
    void SetSpeedUp()
    {
        t = TimeKeeper.AddFuncTimer(SimulationManager.main.SimulationTickPeriod * 2 * 7, f =>
        {
            SimulationManager.main.SetPeriod(Mathf.Lerp(startSimulationSpeed, startSimulationSpeed * 0.5f, f));

        });

        Player.Swap();
    }

    void CancelSpeedUp()
    {
        if (t != null) t.Cancelled = true;
        float oldTime = SimulationManager.main.SimulationTickPeriod;
        if (oldTime == startSimulationSpeed) return;
        t = TimeKeeper.AddFuncTimer(SimulationManager.main.SimulationTickPeriod * 0.5f, f =>
       {
           SimulationManager.main.SetPeriod(Mathf.Lerp(oldTime, startSimulationSpeed * 0.5f, 1 - f));

       });

        Player.Play();
    }


    [Button]
    private void Win()
    {
        Output.OnItemEntered -= ItemGot;

        HideHUD?.Invoke();

        WinScreen.Show(Money > 0, Money > LevelMeta.main.Data.Data[LevelMeta.main.Cur].BestMoney);

        if (Money < 0 || !LevelMeta.main.isNextLevel) WinScreen.Next.gameObject.SetActive(false);
        else WinScreen.Next.Clicked += () => LevelMeta.main.LoadLevel(LevelMeta.main.Cur + 1);

        WinScreen.Restart.Clicked += () => LevelMeta.main.LoadLevel(LevelMeta.main.Cur);

        WinScreen.Exit.Clicked += () => LevelMeta.main.LoadScene("Level Select");


        LevelMeta.main.Win(Money);

        TimeKeeper.AddFuncTimer(SimulationManager.main.SimulationTickPeriod * 2 * 7, f =>
        {
            SimulationManager.main.SetPeriod(Mathf.Lerp(startSimulationSpeed, startSimulationSpeed * 0.5f, 1 - f));

        });
    }
}
