using UnityEngine;
using UnityEngine.UI;

public class ItemElement : MonoBehaviour
{
    public Vector3 PreviousPosition;
    public int PreviousRotation;

    public ItemState state;

    public Item Parent;

    public SpriteRenderer sr;
    public Image img;

    public SpriteRenderer faceSR;
    public Image faceIMG;

    public GameObject Face;
    
    public bool FaceWasActive;
    public void SavePrevious()
    {
        FaceWasActive = Face.gameObject.activeSelf;
        PreviousPosition = transform.position - Parent.transform.position; // assume position is correct
        PreviousRotation = state.Rotation;
    }

    public void LoadState(ItemState s)
    {
        state = s;
        if (sr != null) sr.sprite = s.ID.sprite;
        if (img != null) img.Set(s.ID.sprite);

        if (faceSR != null) faceSR.sprite = s.ID.face;
        if (faceIMG != null) faceIMG.Set(s.ID.face);

        Face.gameObject.SetActive(s.Face);
        Face.transform.localEulerAngles = ItemComposite.GetRotation(s.RelativeFaceRotation);

        


    }

    public Vector3 GetIdealLocalPosition()
    {
        return Parent.GetLocalPosition(this);
    }

    void Update()
    {
        if (Time.timeScale == 0) return;

        if (Face.activeSelf)
        {
            float speed = 2;

            float t = Mathf.Sin(Time.time * speed) * 0.5f + 0.5f;

            float x = Mathf.Lerp(0.9f, 1.1f, t);
            
            Face.transform.localScale = new Vector3(x, 2 - x);
        }
        
        
    }
}
