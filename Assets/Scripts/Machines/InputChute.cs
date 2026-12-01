using UnityEngine;
using UnityEngine.Rendering;

public class InputChute : Machine
{
    public int SpawnPeriod;
    public ItemByRows ToSpawn;


    public Transform dropFrom;

    int timer;

    public Bulger Bulge;

    public override void Initialise()
    {
        base.Initialise();
        InitialiseInventory(SpawnPeriod);

        Item i = ItemManager.main.CreateByRows(ToSpawn);
        i.transform.parent = transform;
        i.name = "Preview";
        i.transform.position = dropFrom.transform.position + Vector3.up * 2;
        i.GetComponent<SortingGroup>().sortingOrder = 10;
        Bulge.ApplyMaterial(i);
    }
    protected override void OnInitialiseOutputs()
    {
        SimulationManager.CreatePhysicsAndAdd(this, dropPos, Vector2.zero);
    }

    public override void OnAddToSimulation()
    {
        base.OnAddToSimulation();
        SimulationManager.main.AddMachine(MainOutput);
    }

    public override void OnBuildingAdded(Building b)
    {

    }
    public override void VisualiseIfOutput(Building b)
    {
        (MainOutput as PhysicsMachine).VisualiseIfOutputAsChild(b);
    }
    protected override void Tick()
    {
        if (TryIncrementItems())
        {
            if (!TransferItem(0, MainOutput, Vector2.zero))
            {
                DestroyItemInInventory(0);
            }
        }


        timer += 1;
        if (timer >= SpawnPeriod)
        {
            Item i = ItemManager.main.CreateByRows(ToSpawn);
            i.transform.position = dropFrom.position + Vector3.up;
            if (!RecieveItem(i, Vector3.zero))
            {
                Destroy(i.gameObject);
            }
            else
            {
                timer = 0;
            }

        }
    }
    public override bool RecieveItem(Item i, Vector3 direction)
    {
        return TrySetItemInInventory(0, i);
    }
    public override bool CanRecieveFromPosition(Vector3 direction, Vector3 pos)
    {
        return false;
    }
    Vector3 dropPos => dropFrom.position + Vector3.left * 0.0f;
    public override void Animate(float percentage)
    {
        AnimateEachItem(percentage, (ind, t, i) =>
        {
            i.transform.position = Vector3.Lerp(dropPos + Vector3.up * 4, dropPos, Mathf.Sqrt(t));
        });

        float timeTilNextSpawn = Mathf.Repeat((percentage + timer - 0.3f) / (SpawnPeriod), 1);
        Bulge.SetCompletion(timeTilNextSpawn);
    }


}
