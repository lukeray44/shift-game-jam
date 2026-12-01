using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class LevelPanel : MonoBehaviour
{
    public TextMeshProUGUI Title, Completion, Best;

    public CoolButton Play;

    public RawImage LevelPreview;

    public ThreeStarDisplay Stars;

    public Transform ItemPreview;

    Item Current;

    public void LoadLevel(int index = -1)
    {
        if (Current != null) Destroy(Current.gameObject);

        if (index == -1)
        {
            Title.text = "Select a Level";
            Completion.text = "";
            Best.text = "";
            Play.gameObject.SetActive(false);
            LevelPreview.gameObject.SetActive(false);
            Stars.gameObject.SetActive(false);
            ItemPreview.gameObject.SetActive(false);
        }
        else
        {
            ItemPreview.gameObject.SetActive(true);
            LevelData data = LevelMeta.main.Levels.Levels[index];
            LevelSaveData save = LevelMeta.main.Data.Data[index];

            Title.text = LevelMeta.main.Levels.LevelTitle(index);
            Play.gameObject.SetActive(true);
            LevelPreview.gameObject.SetActive(true);
            LevelPreview.texture = data.LevelScreenshot;



            Current = ItemManager.main.Create(ItemManager.main.GetStateStructure(data.Target), null, true);
            Current.transform.parent = ItemPreview;
            Current.GetComponent<SortingGroup>().sortingOrder = 100;
            Current.GetComponent<SortingGroup>().sortingLayerID = SortingLayer.NameToID("UI");
            Current.transform.position = ItemPreview.transform.position;


            foreach (var e in Current.Elements)
            {
                e.enabled = false;
            }

            float max = 2.5f;
            float scalar = max / Mathf.Max(Current.state.size.x, Current.state.size.y, 2);
            Current.transform.localScale *= scalar;

            if (save != null && save.Beaten)
            {
                Completion.text = "Level Completed!";
                Best.text = $"Best: ${save.BestMoney}<size=70%>/${data.Money}";
                Stars.gameObject.SetActive(true);
                Stars.Init(data, save.BestMoney);
            }
            else
            {
                  Stars.gameObject.SetActive(false);
                Completion.text = "Not Completed";
                Best.text = "";

            }
        }
    }
}
