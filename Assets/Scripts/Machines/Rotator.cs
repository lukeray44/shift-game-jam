using UnityEngine;

public class Rotator : Conveyor
{

    public override bool RecieveItem(Item i, Vector3 direction)
    {
        if (base.RecieveItem(i, direction))
        {
            if (Modify(i))
            {
                Activate();

            }
            return true;
        }
        return false;
    }

    public override void Animate(float percentage)
    {
        base.Animate(percentage);

        AnimateEachItem(percentage, (i, t, item) =>
        {
           item.LerpPosition(t); 
        });
    }

    public bool Modify(Item i)
    {
        i.SaveChildrenLocalPositions();
        i.state.Rotate(1);
        return true;
    }
}
