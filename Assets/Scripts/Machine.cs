using System;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;


public abstract class Machine : MonoBehaviour
{
    public Building Building;
    public bool IsRoot;
    public bool IsLoopRoot;
    public bool Added;

    public bool InActive;
    public virtual int ExtraOutputs()
    {
        return 0;
    }
    int lastTick;
    public int SimulationPriority;
    int childrenCountSimulated;

    public bool NoInputs;
    Vector3 size;
    public void Start()
    {
        if (sr != null)
            size = sr.transform.localScale;
    }

    public SpriteRenderer sr;
    [OnInspectorInit]
    void getsr()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
    }
    public Sprite Normal, Active;

    public bool ActivatedThisTick => activeTick == SimulationManager.TickIndex; 
    int activeTick;
    public AudioClip Activated;
    public void Activate()
    {
        activeTick = SimulationManager.TickIndex;
        if (Activated != null)
        {
            SimulationManager.main.ActivateSFX(Activated);
        }
    }

    public void ActivateAnim(float percentage)
    {

        if (sr != null && Active != null && Normal != null)
        {
            if (ActivatedThisTick)
            {
                sr.sprite = Active;

                sr.transform.localScale = Vector3.Lerp(new Vector3(size.x * 0.8f, size.y * 1.5f), size, LeanTween.easeOutExpo(0, 1, percentage));
            }
            else
            {
                sr.sprite = Normal;
            }
        }
    }

    public void TryTickRecursive()
    {

        childrenCountSimulated++;
        if (childrenCountSimulated >= OutputMachines.Count + ExtraOutputs())
        {
            childrenCountSimulated = 0;
            if (lastTick != SimulationManager.TickIndex)
            {
                lastTick = SimulationManager.TickIndex;

                Tick();
                int offset = 0;
                // recursively tick from end to start
                int count = InputMachines.Count;
                for (int i = 0; i < count; i++)
                {
                    Machine m = InputMachines[(i + offset) % count];

                    m.TryTickRecursive();
                }

            }
        }

    }

    int inputOffset = 0;
    public void LoopInputs()
    {
        int count = InputMachines.Count;
        inputOffset += 1;
        inputOffset %= count;
    }

    public void TickSelf()
    {
        Tick();
    }

    protected abstract void Tick();

    public abstract void Animate(float percentage);

    public virtual void OnBuildingAdded(Building b)
    {

    }


    public virtual void Visualise(Machine previous, bool foundFuture = false)
    {

        VisualiseSelf(foundFuture);
        if (previous == null)
        {
            foreach (Machine m in InputMachines)
            {
                if (m != previous) m.Visualise(this);
            }

            if (!foundFuture)
            {
                foreach (Machine m in OutputMachines)
                {

                    if (m != previous) m.Visualise(this);
                }
            }

        }
    }
    public virtual void PreviousMachineVisualisedThis(Machine prev)
    {

    }
    public virtual void VisualiseSelf(bool foundOutput = false)
    {

    }

    public virtual void VisualiseIfOutput(Building b)
    {

    }

    public virtual void OnAddToSimulation()
    {

    }
    public virtual void OnRemoveFromSimulation()
    {

    }

    public virtual void Initialise()
    {
        if (outputIsPreset == null) outputIsPreset = OutputMachines.Count > 0;
        InitialiseOutputs();
    }
    bool? outputIsPreset;
    public void InitialiseOutputs()
    {
        if (!(outputIsPreset != null && outputIsPreset.Value))
        {
            OutputMachines = new List<Machine>();

            OnInitialiseOutputs();
        }

    }
    public void UpdateIsRoot()
    {

        if (MainOutput == null && ExtraOutputs() == 0)
        {
            if (!IsRoot) SimulationManager.main.AddRoot(this);
        }
        else
        {
            if (IsRoot) SimulationManager.main.RemoveRoot(this);
        }
    }
    protected virtual void OnInitialiseOutputs()
    {

    } // find connections


    // public void Visualise(Machine previous, bool foundFuture = false)
    // {
    //     if (previous == null || AlwaysVisualiseInputs)
    //     {
    //         foreach (Machine m in InputMachines)
    //         {
    //             if (m != previous) m.Visualise(this);
    //         }
    //     }
    //     if (previous == null || AlwaysVisualiseOutputs)
    //     {
    //         foreach (Machine m in OutputMachines)
    //         {
    //             if (m != previous) m.Visualise(this);
    //         }


    //     }

    //     VisualiseOutputs();
    // }
    // protected virtual void VisualiseOutputs()
    // {
    //     if (Building == null) return;

    //     Vector3 dir = Vector3.right * Building.DirectionX;

    //     if (MainOutput != null)
    //     {
    //         foreach (Machine m in OutputMachines)
    //         {
    //             if (m == null) return;

    //             Vector3 pos = m.GetItemTarget(dir);
    //             Visualiser.DrawSpritePointer(GetItemTarget(-dir), pos);
    //         }
    //     }
    //     else
    //     {
    //         Visualiser.DrawSpritePointer(GetItemTarget(dir), GetItemTarget(-dir));
    //     }

    // }


    public void AnimateEachItem(float percentage, Action<int, float, Item> act) // index, percentage, item
    {
        if (percentage < 0)
        {
            Debug.Log("Negative" + percentage);
            return;
        }
        for (int i = 0; i < Inventory.Length; i++)
        {
            float t = (percentage + i) / (float)Inventory.Length;

            Item item = GetItemInInventory(i);
            if (item != null && !ItemIsStuck(i))
            {

                act(i, t, item);
            }

        }
    }

    public List<Machine> InputMachines = new List<Machine>(); // machines that provide input
    public Machine MainInput => InputMachines.Count == 0 ? null : InputMachines[0];

    public List<Machine> OutputMachines = new List<Machine>(); // machines where this outputs
    public Machine MainOutput => OutputMachines.Count == 0 ? null : OutputMachines[0];

    public void AddOutput(Machine output)
    {
        if (output == null) return;

        OutputMachines.Add(output);
        output.InputMachines.Add(this);

        OnOutputAdded(output);
        output.OnInputAdded(this);

        if (IsRoot)
        {
            SimulationManager.main.RemoveRoot(this);
        }

        SimulationManager.main.CheckForLoop(this);

        if (OutputMachines.Count > 1) OutputMachines = OutputMachines.OrderByDescending(a => a.SimulationPriority).ToList();
        if (output.InputMachines.Count > 1) output.InputMachines = output.InputMachines.OrderByDescending(a => a.SimulationPriority).ToList();
    }

    int overflowPrevention;
    public void RemoveOutput(Machine output, bool suppressInitialise = false)
    {
        if (!OutputMachines.Contains(output))
        {
            output.InputMachines.Remove(this);
            return;
        }
        OutputMachines.Remove(output);
        output.InputMachines.Remove(this);

        OnOutputRemoved(output);
        output.OnInputRemoved(this);

        if (!suppressInitialise) InitialiseOutputs();

        UpdateIsRoot();

    }

    public bool CheckForLoop(Machine target, HashSet<Machine> traversed, out Machine previous)
    {
        previous = this;
        foreach (Machine m in OutputMachines)
        {
            if (m.IsLoopRoot) continue;
            if (m == target) return true;
            if (traversed.Contains(m))
            {
                continue;
            }
            traversed.Add(m);
            if (m.CheckForLoop(target, traversed, out previous)) return true;
        }

        return false;
    }
    public virtual void OnOutputAdded(Machine output)
    {

    }
    public virtual void OnInputAdded(Machine input)
    {

    }

    public virtual void OnInputRemoved(Machine input)
    {

    }

    public virtual void OnOutputRemoved(Machine input)
    {

    }

    #region Inventory
    [SerializeField]
    Item[] Inventory = new Item[0];

    public int InventoryLength => Inventory.Length;

    bool[] IsStuck = new bool[0];
    public int ItemCount;
    int inventoryOffset;

    // adjust index of each item, returning
    public bool TryIncrementItems()
    {
        if (InventoryLength == 0) return false;

        inventoryOffset -= 1;
        inventoryOffset = (int)Mathf.Repeat(inventoryOffset, Inventory.Length);

        if (IsStuck != null)
        {
            for (int i = 0; i < IsStuck.Length; i++)
            {
                IsStuck[i] = false;
            }
        }


        return GetItemInInventory(0) != null;
    }
    public void UndoIncrementAndCompress()
    {

        inventoryOffset -= 1;
        SetItemIsStuck(-1);
        CompressItems();
    }

    // iterate through list moving each up one if there's an empty space
    public void CompressItems()
    {

        for (int i = Inventory.Length - 1; i > 0; i--)
        {
            if (IsEmptyInInventory(i))
            {
                Item prev = GetItemInInventory(i - 1);
                if (prev != null)
                {
                    SetItemInInventory(i, prev);
                    RemoveItemInInventory(i - 1);
                    SetItemIsStuck(i);
                }

            }

        }

        if (!IsEmptyInInventory(0)) SetItemIsStuck(0);

    }

    public void TransferInventory(Machine from)
    {
        int minLength = Mathf.Min(from.InventoryLength, InventoryLength);

        for (int i = 0; i < minLength; i++)
        {
            TrySetItemInInventory(i, from.GetItemInInventory(i));
            from.RemoveItemInInventory(i);
        }
    }

    public void InitialiseInventory(int length)
    {
        if (Inventory.Length != length) Inventory = new Item[length];

        IsStuck = new bool[length];
    }
    public bool ItemIsStuck(int index)
    {
        return IsStuck[GetInventoryIndex(index)];
    }
    public void SetItemIsStuck(int index, bool stuck = true)
    {
        IsStuck[GetInventoryIndex(index)] = stuck;
    }
    public int GetInventoryIndex(int index)
    {
        return (int)Mathf.Repeat(index + inventoryOffset, Inventory.Length);
    }
    public Item GetItemInInventory(int index)
    {
        return Inventory[GetInventoryIndex(index)];
    }
    public bool IsEmptyInInventory(int index)
    {
        return GetItemInInventory(index) == null;
    }
    public void RemoveItemInInventory(int index)
    {
        if (!IsEmptyInInventory(index))
        {
            ItemCount--;
            SetItemInInventory(index, null);
        }
    }
    void SetItemInInventory(int index, Item i)
    {
        int ind = GetInventoryIndex(index);
        if (i != null) i.transform.parent = transform;
        else IsStuck[ind] = false;
        Inventory[ind] = i;

    }
    public bool TrySetItemInInventory(int index, Item i)
    {
        if (Inventory.Length == 0) return false;
        if (GetItemInInventory(index) != null) return false;
        if (i == null) return false;

        ItemCount++;
        i.SavePosition();
        Inventory[GetInventoryIndex(index)] = i;
        if (i != null) i.transform.parent = transform;
        if (i == null) IsStuck[GetInventoryIndex(index)] = false;
        else i.parent = this;
        return true;
    }

    public virtual bool RecieveItem(Item i, Vector3 direction)
    {
        return false;
    }
    public virtual Vector3 GetItemTarget(Vector3 direction)
    {
        return transform.position;
    }
    public void DestroyItemInInventory(int i)
    {
        if (!IsEmptyInInventory(i))
        {
            Destroy(GetItemInInventory(i).gameObject);
            RemoveItemInInventory(i);
        }

    }
    public virtual bool CanRecieveInDirection(Vector3 direction)
    {
        if (NoInputs) return false;
        return true;
    }
    public virtual bool CanRecieveFromPosition(Vector3 direction, Vector3 pos)
    {
        return CanRecieveInDirection(direction);
    }
    public bool TransferItem(int index, Machine target, Vector3 direction)
    {
        if (IsEmptyInInventory(index)) return false;

        Item toMove = GetItemInInventory(index);
        if (target != null && target.CanRecieveInDirection(direction) && target.RecieveItem(toMove, direction))
        {
            RemoveItemInInventory(index);
            SetItemIsStuck(index, false);
            return true;
        }

        SetItemIsStuck(index, true);
        return false;
    }

    #endregion


    // debug
    public Item[] Debug_StartWith;


#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        UnityEditor.Handles.color = Color.green;


        void drawArrow(Vector3 start, Vector3 end, float headWidth = 0.2f, float headLength = 0.2f)
        {
            Vector3 dir = (end - start).normalized; // start -> end
            Vector3 perp = new Vector3(dir.y, -dir.x);

            UnityEditor.Handles.DrawLine(start, end, 3);
            UnityEditor.Handles.DrawLine(end, end - dir * headLength + perp * headWidth, 3);
            UnityEditor.Handles.DrawLine(end, end - dir * headLength - perp * headWidth, 3);
        }

        foreach (Machine m in OutputMachines)
        {
            drawArrow(transform.position, m.transform.position);
        }

        UnityEditor.Handles.color = Color.red;
        foreach (Machine m in InputMachines)
        {
            drawArrow(m.transform.position, transform.position);
        }
    }
#endif

    public bool Piecewise(float t, float startIndex, out float p)
    {
        return Piecewise(t, startIndex, InventoryLength, out p);
    }
    public bool Piecewise(float t, float startIndex, float endIndex, out float p)
    {
        t *= InventoryLength;
        t -= startIndex;
        t /= (float)(endIndex - startIndex);

        p = t;

        return p > 0 && p <= 1;
    }

}

