using UnityEngine;

public class Conveyor : adjacencyMachine
{
    public int Length = 1;
    public override void Initialise()
    {
        InitialiseInventory(Length);
        base.Initialise();
    }
    public override void Animate(float percentage)
    {
        Vector3 end = MainOutput == null ? GetItemTarget(Vector3.left * Building.DirectionX) : MainOutput.GetItemTarget(Vector3.right * Building.DirectionX);

        AnimateEachItem(percentage, (i, t, item) =>
        {
            item.transform.position = Vector3.Lerp(item.PreviousPosition, end, t);
        });

        base.Animate(percentage);
    }
    public override Vector3 GetItemTarget(Vector3 direction)
    {
        if (direction == Vector3.down && Building.GridSize.x != 1) return Vector3.Lerp(GetItemTarget(Vector3.right), GetItemTarget(Vector3.left), 0.5f);
        return base.GetItemTarget(direction);
    }
    protected override void OnInitialiseOutputs()
    {
        base.OnInitialiseOutputs();

        if (MainOutput == null)
        {
            SimulationManager.CreatePhysicsAndAdd(this, GetItemTarget(Vector3.left * Building.DirectionX), vel);
        }

    }

    Vector3 vel => (Vector2)Building.Direction * 2.1f;

    protected override void Tick()
    {
        if (TryIncrementItems())
        {
            if (MainOutput == null) DestroyItemInInventory(0);
            else if (!TransferItem(0, MainOutput, Vector3.right * Building.DirectionX))
            {
                UndoIncrementAndCompress();
            }
        }
    }

    public override bool CanRecieveFromPosition(Vector3 direction, Vector3 pos)
    {
        if (Building.Direction.y == 0)
        {
            Vector3 exit = GetItemTarget(Vector3.left * Building.DirectionX);

            float x = Mathf.Abs(exit.x - pos.x);
            if (x < 0.1f) return false;

            float dot = Vector3.Dot(Vector3.left * Building.DirectionX, (transform.position - pos).normalized);
            if (dot > 0.8f) return false;
        }


        return base.CanRecieveFromPosition(direction, pos);
    }


    public override void OnAddToSimulation()
    {
        base.OnAddToSimulation();

        if (MainOutput is PhysicsMachine phys && !phys.Added)
        {
            SimulationManager.main.AddMachine(phys);
        }
    }

    public override void OnVisualiseIfNoInput(Building b)
    {
        base.OnVisualiseIfNoInput(b);

        if (MainOutput != null && MainOutput is PhysicsMachine phy)
        {
            phy.VisualiseIfOutputAsChild(b);
        }
    }

    public override void VisualiseSelf(bool foundOutput = false)
    {
        base.VisualiseSelf(foundOutput);


        if ((MainOutput == null) && !foundOutput)
        {
            Visualiser.VisualisePhysics(Building, GetItemTarget(Vector3.left * Building.DirectionX), vel);
        }

    }

}