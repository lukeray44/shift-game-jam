using System;
using System.Collections.Generic;
using UnityEngine;

public class Item : MonoBehaviour
{
    public Machine parent;

    public Vector3 PreviousPosition;
    public void SavePosition()
    {
        PreviousPosition = transform.position;
    }

    public ItemComposite state;
    public List<ItemElement> Elements = new List<ItemElement>();

    public const float ElementRadius = 0.6f;

    public Vector3 GetLocalPosition(ItemElement e)
    {
        return e.state.localPosition * ElementRadius;
    }

    public void PositionChildren()
    {
        foreach (var e in Elements)
        {
            PositionChild(e);
        }
    }
    public void SaveChildrenLocalPositions()
    {
        foreach (var e in Elements) e.SavePrevious();
    }
    public void LerpPosition(float t)
    {
        foreach (ItemElement e in Elements)
        {
            e.transform.position = Vector3.Lerp(e.PreviousPosition, e.GetIdealLocalPosition(), t) + transform.position;

            float rotDelta = e.state.Rotation - e.PreviousRotation;

            rotDelta = Mathf.Repeat(rotDelta, 4);
            if (rotDelta == 3) rotDelta = -1;
            if (rotDelta == -3) rotDelta = 1;

            e.transform.localEulerAngles = ItemComposite.GetRotation(e.PreviousRotation) + ItemComposite.GetRotation((int)rotDelta) * t;
        }
    }
    public void PositionChild(ItemElement e)
    {
        e.transform.position = transform.position + GetLocalPosition(e);
        e.transform.localEulerAngles = e.state.GetRotation();
        e.Face.gameObject.SetActive(e.state.Face);
    }

    public void AddElement(ItemElement e)
    {
        e.Parent = this;
        Elements.Add(e);
        e.transform.parent = transform;
    }

    public bool AddFace()
    {
        bool b = state.SetFace(true);

        if (b)
        {
            foreach (ItemElement e in Elements)
            {
                if (!e.FaceWasActive) e.Face.transform.localEulerAngles = ItemComposite.GetRotation(e.state.RelativeFaceRotation);
            }
        }
        return b;

    }

    int lastBounceIndex;

    public void Bounce(int i, bool horizontal)
    {

        if (i != lastBounceIndex)
        {

            lastBounceIndex = i;
            gameObject.LeanCancel();

            if (horizontal)
            {
                transform.localScale = new Vector3(1.25f, 0.5f);
            }
            else
            {
                transform.localScale = new Vector3(0.5f, 1.5f);
            }

            transform.LeanScale(Vector3.one, 0.3f).setEaseOutCubic();

            ItemManager.main.BounceSFX();
        }
    }
}

[System.Serializable]
public class ItemState
{
    public ItemType ID;
    public int Rotation;
    public int RelativeFaceRotation;
    public bool Face;
    public Vector2 localPosition;

    public ItemState(ItemType ID, Vector2 localPosition, int rotation, bool face)
    {
        this.ID = ID;
        this.localPosition = localPosition;
        Rotation = rotation;

        if (face) RelativeFaceRotation = (int)Mathf.Repeat(-Rotation, 4);
        Face = face;
    }

    public override int GetHashCode()
    {
        float rotationAdj = Mathf.Repeat(Rotation, (int)ID.symmetry);
        int faceHash = (Mathf.Repeat(Rotation + RelativeFaceRotation, 4) ).ToString().GetHashCode() * 100;
        if (!Face) faceHash = 0;
        return ID.ID.ToString().GetHashCode() + rotationAdj.ToString().GetHashCode() * 20 + faceHash + ItemComposite.GetDoubledInt2(localPosition).GetHashCode() + (Face ? 10000 : 5000);
    }

    public Vector3 GetRotation()
    {
        return Vector3.forward * Rotation * 90;
    }

    public void SetRotation(int i)
    {
        Rotation = i; ;
    }

    public void Log()
    {
        Debug.Log(ID.ID.ToString() + "\n" + Mathf.Repeat(Rotation, (int)ID.symmetry).ToString() + "\n" + ItemComposite.GetDoubledInt2(localPosition).ToString() + "\n" + GetHashCode().ToString());
    }
}
[System.Serializable]
public class ItemComposite
{
    public HashSet<int> ItemCodes = new HashSet<int>();
    public List<ItemState> Items = new List<ItemState>();

    public Vector2 minLocal, maxLocal;

    public Vector3 size => maxLocal - minLocal + Vector2.one;
    public Vector3 centre => (minLocal + maxLocal) * 0.5f;

    public bool SetFace(bool face)
    {
        bool wasChange = false;
        foreach (ItemState i in Items)
        {
            if (i.Face != face)
            {
                wasChange = true;
                i.Face = face;
                i.RelativeFaceRotation = (int)Mathf.Repeat(-i.Rotation, 4);
            }

        }

        ItemCodes.Clear();
        foreach (ItemState e in Items)
        {
            ItemCodes.Add(e.GetHashCode());
        }
        return wasChange;
    }
    public static Vector3 GetRotation(int Rotation)
    {
        return Vector3.forward * Rotation * 90;
    }
    public static Vector2Int GetDoubledInt2(Vector2 round)
    {
        return new Vector2Int(Mathf.RoundToInt(round.x * 2), Mathf.RoundToInt(round.y * 2));
    }
    public void Add(ItemType i, Vector2 position, int rotation, bool face)
    {
        ItemState state = new ItemState(i, position, rotation, face);

        Add(state);
    }
    public void Add(ItemState state)
    {
        minLocal = Vector2.Min(minLocal, state.localPosition);
        maxLocal = Vector2.Max(maxLocal, state.localPosition);

        Items.Add(state);
        ItemCodes.Add(state.GetHashCode());
    }

    public void UpdateItem(ItemState s, System.Action<ItemState> act)
    {
        ItemCodes.Remove(s.GetHashCode());
        act(s);
        ItemCodes.Add(s.GetHashCode());
    }

    public void Rotate(int i)
    {
        Quaternion rotateBy = Quaternion.Euler(0, 0, i * 90f);


        minLocal = Vector2.positiveInfinity;
        maxLocal = Vector2.negativeInfinity;
        foreach (ItemState e in Items)
        {
            e.localPosition = (rotateBy * e.localPosition);
            if (Mathf.Abs(e.localPosition.x) < 0.1f) e.localPosition.x = 0;
            if (Mathf.Abs(e.localPosition.y) < 0.1f) e.localPosition.y = 0;
            e.SetRotation(e.Rotation + i);

            minLocal = Vector2.Min(minLocal, e.localPosition);
            maxLocal = Vector2.Max(maxLocal, e.localPosition);
        }

        ItemCodes.Clear();

        Vector2 bottomCentre = new Vector2(Mathf.Lerp(minLocal.x, maxLocal.x, 0.5f), minLocal.y);
        foreach (ItemState e in Items)
        {
            e.localPosition -= bottomCentre;
            ItemCodes.Add(e.GetHashCode());
        }
        maxLocal -= bottomCentre;
        minLocal -= bottomCentre;


    }

    // won't update hash map, assume discard
    public void Translate(Vector2 pos)
    {
        minLocal += pos;
        maxLocal += pos;

        foreach (ItemState s in Items)
        {

            s.localPosition += pos;
        }
    }

    public static ItemComposite CreateByRows(params ItemCreationData[][] rows)
    {
        ItemComposite c = new ItemComposite();

        float getAxis(float count, int index)
        {
            if (count == 1) return 0;

            count -= 1f;
            return Mathf.Lerp(-count * 0.5f, count * 0.5f, index / (count));
        }

        float spany = rows.Length;
        int y = rows.Length - 1;
        foreach (ItemCreationData[] idRow in rows)
        {
            float ypos = y;


            int x = 0;
            float spanx = idRow.Length;
            foreach (ItemCreationData id in idRow)
            {
                float xpos = getAxis(spanx, x);

                c.Add(id.Item, new Vector2(xpos, ypos), id.Rotation, id.ShowFace);

                x++;
            }

            y--;
        }

        return c;
    }


    // c1 is joined to c2 in direction dir
    // eg if dir = up, c2 is attached to the top of c2
    public static ItemComposite Merge(ItemComposite c1, ItemComposite c2, Vector2Int dir)
    {
        Vector2 multiply(Vector2 v1, Vector2 v2) => new Vector2(v1.x * v2.x, v1.y * v2.y);

        c2.Translate(multiply(dir, c1.size));



        ItemComposite composite = new ItemComposite();

        foreach (ItemState s in c1.Items)
        {

            composite.Add(s);

        }

        foreach (ItemState s in c2.Items)
        {

            composite.Add(s);

        }

        return composite;
    }


    public override bool Equals(object obj)
    {
        if (obj is ItemComposite c)
        {
            return c == this;
        }
        return false;
    }
    public static bool operator ==(ItemComposite o1, ItemComposite o2)
    {
        foreach (ItemState c in o1.Items)
        {
            if (!o2.ItemCodes.Contains(c.GetHashCode()))
            {
                return false;
            }
        }

        foreach (ItemState c in o2.Items)
        {
            if (!o1.ItemCodes.Contains(c.GetHashCode()))
            {
                return false;
            }
        }

        return true;
    }

    public static bool operator !=(ItemComposite c1, ItemComposite c2)
    {
        return !(c1 == c2);
    }

    public override int GetHashCode()
    {
        int h = 0;
        foreach (var c in Items)
        {
            h += c.GetHashCode();
        }
        return h;
    }

    public void Log()
    {
        Debug.Log("LOGGING ITEM");
        foreach (var e in Items) e.Log();
    }
}