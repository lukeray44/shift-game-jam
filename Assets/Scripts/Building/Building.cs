using System;
using UnityEngine;

public class Building : MonoBehaviour
{
    public BuildingData Data;
    public Vector2Int GridPos;
    public Vector2Int GridSize = new Vector2Int(1, 1);

    public bool AutoAdd;

    public Vector2Int Direction = Vector2Int.right;

    public int DirectionX => (int)Mathf.Sign(Direction.x);

    void Start()
    {
        if (AutoAdd)
        {
            GridPos = PositionToCell();
            Position(GridPos);
            BuildingManager.main.AddBuilding(this);
        }
    }
    public bool CantDestroy;

    public bool Destroyable => !CantDestroy && Data != null && !AutoAdd;

    void OnDrawGizmos()
    {
#if UNITY_EDITOR

        if (BuildingManager.Editor != null)
        {
            GridPos = PositionToCell();
            Position(GridPos);
            BuildingManager.CellAreaGizmo(GridPos, GridSize);
        }

#endif
    }

    public Machine[] Simulators;

    public Machine MainSimulator => (Simulators == null || Simulators.Length == 0) ? null : Simulators[0];

    public virtual bool CanPlaceHere(Vector2Int pos)
    {
        return BuildingManager.main.FindOverlappingBuilding(this, pos) == null;

    }

    public virtual bool Rotate()
    {
        return false;
    }

    public virtual void SetRotation(Vector2Int rotation)
    {
        Direction = rotation;
    }

    public virtual void Position(Vector2Int position)
    {
        transform.position = BuildingManager.main.GetAreaCentre(GridPos, GridSize);
    }

    public virtual Vector2Int PositionToCell()
    {
        return BuildingManager.main.GetAreaPositionLocal(transform.position, GridSize);
    }

    public void ForeachTile(Action<Vector2Int> act)
    {
        Vector2Int pos = new Vector2Int();
        for (pos.x = GridPos.x; pos.x < GridPos.x + GridSize.x; pos.x++)
        {
            for (pos.y = GridPos.y; pos.y < GridPos.y + GridSize.y; pos.y++)
            {
                act(pos);
            }
        }
    }

    public bool ContainsTile(Vector2Int pos)
    {
        if (pos.x >= GridPos.x && pos.x < GridPos.x + GridSize.x
        && pos.y >= GridPos.y && pos.y < GridPos.y + GridSize.y)
        {
            return true;
        }
        return false;
    }
    
    public virtual Machine GetPhysicsOutput(Vector3 endPos, Vector3 velocity)
    {
        return MainSimulator;
    }

    public virtual void VisualisePhysics(Vector3 endPos, Vector3 velocity, Vector3 dir)
    {
        MainSimulator.VisualiseSelf();
    }

}
