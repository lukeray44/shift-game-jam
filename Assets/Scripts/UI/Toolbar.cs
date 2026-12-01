using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Toolbar : UIPanel
{
    public UICursor Cursor;
    public BuildingInterface BuildingControls;
    public ToolbarButton NotchPrefab;

    public List<ToolbarButton> Children;

    public Tooltip Tooltip;

    public BuildingData[] debug_toAdd;

    public Image ToolbarBacking;

    public RectTransform ButtonsParent;

    public CanvasGroup alpha;

    public ToolbarButton GetBuildingButton(BuildingData b)
    {
        foreach (var c in Children)
        {
            if (c.Data == b) return c;
        }
        return null;
    }
    void Awake()
    {
        foreach (BuildingData b in debug_toAdd)
        {
            AddButton(b);
        }


        LayoutRebuilder.ForceRebuildLayoutImmediate(ButtonsParent);

        ToolbarBacking.rectTransform.sizeDelta = ButtonsParent.sizeDelta;


    }
    void Start()
    {
         LayoutRebuilder.ForceRebuildLayoutImmediate(ButtonsParent);
        ToolbarBacking.rectTransform.sizeDelta = ButtonsParent.sizeDelta;
    }

    public void Hide()
    {
        alpha.alpha = 0;
    }

    public void Show()
    {
        alpha.alpha = 0.5f;
        alpha.LeanAlpha(1, 0.1f).setEaseOutCubic();
        transform.position += Vector3.down;
        transform.LeanMove(transform.position + Vector3.up, 0.1f).setEaseOutCubic();
    }

    public void HideButtons(params BuildingData[] toHide)
    {
        foreach (ToolbarButton b in Children)
        {
            bool isInList = false;
            foreach (var d in toHide)
            {
                if (b.Data == d)
                {
                    isInList = true;
                    break;
                }
            }

            if (!isInList) b.gameObject.SetActive(false);
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(ButtonsParent);

        ToolbarBacking.rectTransform.sizeDelta = ButtonsParent.sizeDelta;
    }

    public AudioClip[] Select;
    public void ShowButton(params BuildingData[] toShow)
    {
        OnEscape();
        int showing = 0;
        foreach (ToolbarButton b in Children)
        {
            foreach (var d in toShow)
            {
                if (b.Data == d)
                {
                    b.gameObject.SetActive(true);
                    b.IsGlowing = true;
                    LayoutRebuilder.ForceRebuildLayoutImmediate(ButtonsParent);
                    Vector3 oldPos = ToolbarBacking.rectTransform.sizeDelta;
                    Vector3 newPos = ButtonsParent.sizeDelta;

                    TimeKeeper.AddFuncTimer((showing + 2) * 0.1f, f =>
                    {
                        ToolbarBacking.rectTransform.sizeDelta = Vector2.Lerp(oldPos, newPos, Mathf.Sqrt(f));
                    });


                    b.transform.position += Vector3.down * 0.5f;
                    b.Alpha.alpha = 0.5f;
                    b.transform.localScale *= 0.8f;

                    b.transform.LeanScale(b.transform.localScale / 0.8f, 0.1f).setEaseOutCubic().setDelay(showing * 0.1f);
                    b.Alpha.LeanAlpha(1, 0.1f).setEaseOutCubic().setDelay(showing * 0.1f);
                    b.transform.LeanMove(b.transform.position + Vector3.up * 0.5f, 0.1f).setEaseOutCubic().setDelay(showing * 0.1f);

                    showing++;
                    break;
                }
            }
        }


    }

    public KeyCode[] numbers = new[] { KeyCode.Alpha1, KeyCode.Alpha2, KeyCode.Alpha3, KeyCode.Alpha4, KeyCode.Alpha5, KeyCode.Alpha6, KeyCode.Alpha7, KeyCode.Alpha8, KeyCode.Alpha9, KeyCode.Alpha0 };
    public void AddButton(BuildingData building)
    {
        ToolbarButton added = Instantiate(NotchPrefab, ButtonsParent);
        added.Load(building);

        Children.Add(added);

        added.OnHoverSet += a => OnChildHovered(added, a);
        added.Clicked += () => OnChildClicked(added);
    }


    ToolbarButton currentlySelected;

    ToolbarButton tooltipShowing;

    public void ShowTooltip(ToolbarButton b)
    {
        if (b != tooltipShowing)
        {
            tooltipShowing = b;
            Tooltip.Show(b.Data, b.transform.position + Vector3.up);
        }
    }
    public void HideTooltip(ToolbarButton b)
    {
        if (b == tooltipShowing)
        {
            tooltipShowing = null;
            Tooltip.Hide();
        }
    }
    public void OnChildHovered(ToolbarButton child, bool isHovered)
    {
        if (isHovered)
        {
            ShowTooltip(child);
        }
        else
        {
            HideTooltip(child);
        }
    }

    void deselectCurrent()
    {
        if (currentlySelected == null) return;

        currentlySelected.SetSelected(false);
        currentlySelected = null;
        BuildingControls.SetPlacing(null);
    }
    public void OnChildClicked(ToolbarButton child)
    {
        Sound.Play(Select.Choose(), 1, 1.5f);
        if (currentlySelected == child)
        {
            OnEscape();
            return;
        }

        deselectCurrent();

        currentlySelected = child;
        Cursor.Select(child.transform.position);
        BuildingControls.SetPlacing(child.Data);
        child.SetSelected(true);
    }

    public void OnEscape()
    {
        Cursor.Hide();
        deselectCurrent();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            OnEscape();
        }

        int ind = 0;
        foreach (KeyCode k in numbers)
        {
            if (ind == Children.Count) break;
            if (Input.GetKeyDown(k))
            {
                int toFind = ind;
                foreach (ToolbarButton g in Children)
                {
                    if (g.gameObject.activeSelf)
                    {
                        toFind--;

                        if (toFind < 0)
                        {
                            OnChildClicked(g);
                            break;
                        }
                    }
                }
                break;
            }
            ind++;
        }

        base.Update();
    }
}
