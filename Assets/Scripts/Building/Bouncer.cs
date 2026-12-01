using UnityEngine;

public class Bouncer : Building
{
    public float BounceFactor = 10;

    Vector3 bounce(Vector3 velocity)
    {
        
        Vector3 normal = new Vector3(-Direction.y, Direction.x);
        float inDirection = -Vector3.Dot(velocity, normal);
        inDirection = Mathf.Max(inDirection, 7);
        velocity *= 0.6f;
        velocity += normal * (inDirection * 1.2f + 5);

        return velocity;
    }
    public override Machine GetPhysicsOutput(Vector3 endPos, Vector3 velocity)
    {
        velocity = bounce(velocity);

        PhysicsMachine m = SimulationManager.CreatePhysics(MainSimulator, endPos, velocity);
        MainSimulator.OutputMachines.Add(m);
        MainSimulator.UpdateIsRoot();
        m.InputMachines.Add(MainSimulator);
        m.OnRecieveItem += MainSimulator.Activate;
 
        return m;
    }

    public override void VisualisePhysics(Vector3 endPos, Vector3 velocity, Vector3 dir)
    {
        velocity = bounce(velocity);
        Visualiser.VisualisePhysics(this, endPos, velocity);
    }

    public override bool CanPlaceHere(Vector2Int pos)
    {
        Vector2Int perp = new Vector2Int(Direction.y, -Direction.x);
        Vector2Int dir = new Vector2Int(Mathf.Abs(Direction.x), Mathf.Abs(Direction.y));


        if (!BuildingManager.main.IsSolidTile(pos + perp)) return false;
        if (!BuildingManager.main.IsSolidTile(pos + dir + perp)) return false;
        
        if (BuildingManager.main.IsAnyTile(pos)) return false;
        if (BuildingManager.main.IsAnyTile(pos + dir)) return false;


        return base.CanPlaceHere(pos);
    }

    public override bool Rotate()
    {
        SetRotation((Vector2Int)(Quaternion.Euler(0, 0, 90) * (Vector2)Direction).Round());

        return true;
    }


    public override void SetRotation(Vector2Int rotation)
    {
        Direction = rotation;
        GridSize = new Vector2Int(2, 1);
        float angle = Mathf.Atan2(rotation.y, rotation.x) * Mathf.Rad2Deg;

        if (Mathf.Repeat(angle, 180) == 90) GridSize = new Vector2Int(1, 2);

        Position(GridPos);
        transform.localEulerAngles = angle * Vector3.forward;
    }

    public override void Position(Vector2Int position)
    {
        transform.position = BuildingManager.main.GetAreaCentre(position, GridSize);
    }

}
