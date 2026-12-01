using TMPro;
using UnityEngine;

public class ContextControls : MonoBehaviour
{
    public BuildingInterface Building;

    public GameObject[] ShowWhileBuilding;
    public TextMeshProUGUI PauseText;

    void Start()
    {
        if (Application.platform == RuntimePlatform.WebGLPlayer)
        {
            PauseText.text = "Tab";
        }

          foreach (GameObject g in ShowWhileBuilding)
            {
                g.SetActive(false);
            }
    }
    bool wasBuilding;

    void Update()
    {
        bool isBuilding = Building.CurrentlyPlacing != null;

        if (wasBuilding != isBuilding)
        {
            wasBuilding = isBuilding;

            foreach (GameObject g in ShowWhileBuilding)
            {
                g.SetActive(wasBuilding);
            }
        }
    }
}
