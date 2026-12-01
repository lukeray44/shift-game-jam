using System;
using UnityEngine;

public class BuildingInterface : MonoBehaviour
{
    public BuildingManager Manager;

    public BuildingData CurrentlyPlacing;
    public Building Placing;
    public AudioClip DestroySFX;
    public BuildingData[] TempToolbar;
    int selectedIndex;
    Vector2Int lastDir = Vector2Int.right;
    void LoadIndex(int index)
    {

        selectedIndex = (int)Mathf.Repeat(index, TempToolbar.Length);

        SetPlacing(TempToolbar[selectedIndex]);
    }
    void ReloadIndex()
    {
        Placing = null;
        SetPlacing(lastAdded);
    }
    BuildingData lastAdded;

    public Action<BuildingData> OnSetPlacing;
    public Action<BuildingData> OnPlace;
    public Action<Building> OnDestroy;
    void Start()
    {
        LevelManager.main.HideHUD += () =>
        {
          cursor.gameObject.SetActive(false);
          Cursor.visible = true;
          enabled = false;  
        };
    }
    public void SetPlacing(BuildingData data)
    {
        setDirty();
        lastAdded = data;
        if (Placing != null)
        {
            Destroy(Placing.gameObject);
        }

        CurrentlyPlacing = data;
        if (data != null)
        {
            if (data.Prefab == null)
            {

                return;
            }
            Placing = Instantiate(data.Prefab);
            Placing.gameObject.SetActive(false);
            Placing.SetRotation(lastDir);
            Placing.Data = data;
        }

        OnSetPlacing?.Invoke(data);
        
    }


    Vector2Int lastPos;
    bool dirty;
    void setDirty()
    {
        dirty = true;

    }

    public WorldCursor cursor;

    public void HighlightTile(Vector2Int tile, Vector2Int size)
    {
        cursor.gameObject.SetActive(true);
        Vector3 worldSize = new Vector3(size.x * Manager.Grid.cellSize.x, size.y * Manager.Grid.cellSize.y);
        cursor.SetPosition(Manager.LocalToWorld(tile) + worldSize * 0.5f - Manager.Grid.cellSize * 0.5f, worldSize);
    }
    public void HighlightBuilding(Building b)
    {
        HighlightTile(b.GridPos, b.GridSize);
    }

    Building selected;
    bool valid;
    bool holdingRightClick;

    void OnDisable()
    {
        Cursor.visible = true;
    }

    Vector2Int heldAt;
    bool leftClickHeld;
    void Update()
    {
        if (Time.timeScale == 0)
        {
            Cursor.visible = true;
            cursor.gameObject.SetActive(false);
            if (Placing != null) Placing.gameObject.SetActive(false);
            return;
        }
        if (UIManager.Hovered)
        {
            if (Placing != null) Placing.gameObject.SetActive(false);
            setDirty();
            cursor.gameObject.SetActive(false);
            Cursor.visible = true;
            return;
        }

        Cursor.visible = false;
        if (float.IsInfinity(Input.mousePosition.x)) return;
        Vector3 input = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        Vector2Int mouseTile = Manager.WorldToLocal(input);
        if (Input.GetMouseButtonUp(1)) holdingRightClick = false;
        if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1)) heldAt = mouseTile;
        leftClickHeld = Input.GetMouseButton(0);
        if (holdingRightClick)
        {
            mouseTile.y = heldAt.y;
        }
        if (CurrentlyPlacing != null && CurrentlyPlacing.DragPlace && leftClickHeld)
        {
            mouseTile.y = heldAt.y;
            if (!Placing.CanPlaceHere(mouseTile))
            {
                if (Placing.CanPlaceHere(mouseTile + Vector2Int.up)) mouseTile.y += 1;
                else if (Placing.CanPlaceHere(mouseTile + Vector2Int.down)) mouseTile.y -= 1;

                heldAt = mouseTile;
            }
            
        }

        bool tileChanged = lastPos != mouseTile || dirty;

        if (tileChanged)
        {
            dirty = false;
            lastPos = mouseTile;
            cursor.gameObject.SetActive(false);
            cursor.SetColor(Color.white);
            selected = Manager.GetBuildingAtPos(mouseTile);
            Visualiser.HideAll();

            
        }

        
        
        if (selected != null)
        {
            if (Input.GetMouseButtonDown(1)) holdingRightClick = true;

            if (holdingRightClick && selected.Destroyable)
            {
                OnDestroy?.Invoke(selected);
                Manager.DeleteBuilding(selected);
                setDirty();
                Sound.Play(DestroySFX);
                return;
            }

            if (tileChanged)
            {
                BuildingManager.main.Visualise(selected);
                HighlightBuilding(selected);
                cursor.SetColor(Color.white);

            }
        }

        if (Placing != null)
        {
           

            if (tileChanged)
            {
                Placing.gameObject.SetActive(true);

                
                Placing.GridPos = mouseTile;
                Placing.Position(mouseTile);

                if (selected == null) HighlightBuilding(Placing);

                valid = Placing.CanPlaceHere(mouseTile);

                if (!valid) cursor.SetColor(Color.red);
                else BuildingManager.main.PreVisualise(Placing);

            }


           

            if (valid && (Input.GetMouseButtonDown(0) || (Input.GetMouseButton(0) && CurrentlyPlacing.DragPlace)))
            {
                Sound.Play(CurrentlyPlacing.Placed.Choose(), CurrentlyPlacing.SFXVolume);
                OnPlace?.Invoke(CurrentlyPlacing);
                Manager.AddBuilding(Placing);
                CurrentlyPlacing = null;
                Placing = null;
                ReloadIndex();
                setDirty();

                return;
            }


        }
        else if (selected == null)
        {
            HighlightTile(mouseTile, Vector2Int.one);
        }

        if (Input.GetKeyDown(KeyCode.R) && Placing != null)
        {
            Placing.Rotate();
            lastDir = Placing.Direction;
            setDirty();
        }

    }


}