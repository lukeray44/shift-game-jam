using UnityEngine;

public class FacePainter : Conveyor
{

    protected override void Tick()
    {
        base.Tick();

        Item addFace = GetItemInInventory(1);
        if (addFace != null && !ItemIsStuck(1))
        {
            if (Modify(addFace))
            {
                Activate();

            }


        }

    }

    public virtual bool Modify(Item i)
    {
        if (i.AddFace())
        {
            foreach (ItemElement e in i.Elements)
            {
                if (e.FaceWasActive) continue;
                e.Face.gameObject.SetActive(true);

                Transform child = e.Face.transform.GetChild(0);

                Vector3 pos = child.transform.localScale;
                child.transform.localScale = Vector3.zero;
                child.LeanScale(pos, 0.3f).setEaseOutCubic();
            }

            return true;
        }
        return false;
    }

}
