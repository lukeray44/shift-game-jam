using UnityEngine;

public class stacker : Conveyor
{
    public Transform targetPos;

    public override void Initialise()
    {
        base.Initialise();

        InitialiseInventory(3);
    }


    public override bool RecieveItem(Item i, Vector3 direction)
    {
        if (direction == Vector3.down) return TrySetItemInInventory(1, i);
        return base.RecieveItem(i, direction);
    }


    protected override void Tick()
    {
        TransferItem(2, MainOutput, Vector3.right * Building.DirectionX);

        Item input1 = GetItemInInventory(0);
        Item input2 = GetItemInInventory(1);

        if (input1 != null && input2 != null)
        {
            Activate();

            RemoveItemInInventory(0);
            RemoveItemInInventory(1);
            input1.SaveChildrenLocalPositions();
            input2.SaveChildrenLocalPositions();

            Item combined = ItemManager.main.Merge(input1, input2, Vector2Int.up);
            TrySetItemInInventory(2, combined);
        }
        else
        {
            if (input1 != null) SetItemIsStuck(0);
            if (input2 != null) SetItemIsStuck(1);
        }
    }

    public override Vector3 GetItemTarget(Vector3 direction)
    {
        if (direction == Vector3.down) return targetPos.position;
        return base.GetItemTarget(direction);
    }

    public override void Animate(float percentage)
    {

        Vector3 outputPos = GetItemTarget(Vector3.left * Building.DirectionX);
        Vector3 inputPos = GetItemTarget(Vector3.right * Building.DirectionX);

        AnimateEachItem(percentage, (i, t, item) =>
        {
            if (i == 0)
            {
                item.transform.position = Vector3.Lerp(item.PreviousPosition, Vector3.Lerp(inputPos, outputPos, 0.5f), percentage);


            }
            else if (i == 2)
            {
                item.transform.position = Vector3.Lerp(item.PreviousPosition, outputPos, percentage);
                item.LerpPosition(percentage);
            }
            else
            {
                item.transform.position = Vector3.Lerp(targetPos.position, targetPos.position + Vector3.down * 0.5f, t);
            }
        });

        ActivateAnim(percentage);
    }

    void OnDrawGizmos()
    {
        Vector3 inputPos = GetItemTarget(Vector3.right * Building.DirectionX);
        Vector3 outputPos = GetItemTarget(Vector3.left * Building.DirectionX);

        Gizmos.color = Color.blue;
        Gizmos.DrawLine(inputPos, outputPos);
    }
}
