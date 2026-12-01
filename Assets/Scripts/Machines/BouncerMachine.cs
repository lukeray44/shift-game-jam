using UnityEngine;

public class BouncerMachine : adjacencyMachine
{
    public override void Animate(float percentage)
    {
        ActivateAnim(percentage);
    }

    protected override void Tick()
    {
        
    }

    public override void OnRemoveFromSimulation()
    {
        base.OnRemoveFromSimulation();

        foreach (Machine m in OutputMachines)
        {
            if (m.MainInput != null)
            {
                m.MainInput.RemoveOutput(m);
                m.InputMachines.Remove(this);
            }
        }
    }
    public override void VisualiseIfOutput(Building b)
    {
        foreach (Machine m in OutputMachines)
        {
            if (m is PhysicsMachine p) p.VisualiseIfOutputAsChild(b);
        }
    }
    public override void OnInputAdded(Machine input)
    {
        input.OutputMachines.Remove(this);


        outputPos(input, out Vector3 pos, out Vector3 vel);
        Machine output = Building.GetPhysicsOutput(pos, vel);
        
        input.AddOutput(output);
        output.InputMachines.Add(this);

        UpdateIsRoot();
    }

    void outputPos(Machine input, out Vector3 pos, out Vector3 vel)
    {
        float dir = Mathf.Sign(transform.position.x - input.transform.position.x);
        pos = GetItemTarget(dir * Vector3.right);
        vel = dir * Vector3.right * 2;
    }

    public override void PreviousMachineVisualisedThis(Machine previous)
    {
        outputPos(previous, out Vector3 pos, out Vector3 vel);
            Building.VisualisePhysics(pos, vel, vel.normalized);
    }

    public override Vector3 GetItemTarget(Vector3 direction)
    {
        if (direction == Vector3.down) return Vector3.Lerp(base.GetItemTarget(Vector3.left), base.GetItemTarget(Vector3.right), 0.5f);
        return base.GetItemTarget(direction);
    }
    public override void OnBuildingAdded(Building b)
    {

    }

    public override void VisualiseSelf(bool foundOutput = false)
    {

    }
}
