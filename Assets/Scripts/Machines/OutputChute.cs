using System;
using UnityEngine;
using UnityEngine.Rendering;

public class OutputChute : Machine
{
    public Transform outputPos;

    public AudioClip Accept;
    public Action<Item> OnItemEntered;

    public SpriteRenderer fail;

    int failAnimTimer = 0;
    public void Failed()
    {

        if (failAnimTimer == 0)
        {
            failAnimTimer = 4;

        }
        else
        {
            failAnimTimer = 3;
            fail.transform.localScale *= 1.2f;
            fail.transform.LeanScale(fail.transform.localScale / 1.2f, 0.2f).setEaseOutCubic();
        }
    }
    public void Success()
    {
        if (failAnimTimer > 1) failAnimTimer = 1;
    }

    public void ShowPreview(ItemComposite item)
    {
        Item i = ItemManager.main.Create(item, null, true);
        i.GetComponent<SortingGroup>().sortingOrder += 50;
        i.transform.position = outputPos.position + Vector3.down * 2;
        i.transform.parent = transform;

        Bulge.ApplyMaterial(i);
    }
    public override bool CanRecieveInDirection(Vector3 direction)
    {
        return direction == Vector3.down;
    }
    public override Vector3 GetItemTarget(Vector3 direction)
    {
        return outputPos.position;
    }
    int tickLastAdded;
    public override bool RecieveItem(Item i, Vector3 direction)
    {
        tickLastAdded = SimulationManager.TickIndex;
        OnItemEntered?.Invoke(i);
        Destroy(i.gameObject);
        Sound.PlayWithDefaultVariation(Accept, 0.5f);
        return true;
    }
    public Bulger Bulge;
    public override void Animate(float percentage)
    {
        float ticksSinceRecievedd = (SimulationManager.TickIndex - tickLastAdded) + percentage;
        Bulge.SetCompletion(ticksSinceRecievedd * 0.5f);
 

        void set(float x)
        {
            fail.transform.position = outputPos.position + Vector3.up * Mathf.Lerp(1, 2, x);
            Color c = fail.color;
            c.a = x;
            fail.color = c;
        }

        if (failAnimTimer == 4)
        {
            set(Mathf.Clamp01(Mathf.Sqrt(percentage) * 2));

        }
        else if (failAnimTimer > 1)
        {
            set(1);
        }
        else if (failAnimTimer == 1)
        {
            set(Mathf.Clamp01(1 - percentage * percentage * 2));

        }
        else if (failAnimTimer == 0)
        {
            Color c = fail.color;
            c.a = 0;
            fail.color = c;
        }
    }

    protected override void Tick()
    {
        if (failAnimTimer > 0) failAnimTimer -= 1;
    }


    public override bool CanRecieveFromPosition(Vector3 direction, Vector3 pos)
    {
        return pos.y > outputPos.position.y && base.CanRecieveFromPosition(direction, pos);
    }
}
