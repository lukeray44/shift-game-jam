using System.Collections.Generic;
using UnityEngine;

public class Victory : MonoBehaviour
{
    public CanvasGroup VictoryText, ThanksText, Button;

    public CoolButton ButtonF;

    Vector3 lowerLeft, upperRight;
    public float Height = 6;
    void Start()
    {
        Vector3 camSize = Camera.main.CamSize() * 0.5f;
        lowerLeft = Camera.main.transform.position.td() - camSize + new Vector3(-3, -3f);
        upperRight = Camera.main.transform.position.td() + new Vector3(camSize.x, -camSize.y) + new Vector3(3f, -3f);

        LeanTween.reset();
        Coroutines.RunCoroutine(Seq());
    }
    public Vector3 GetPos(float completion)
    {
        float x = Mathf.Lerp(lowerLeft.x, upperRight.x, completion);
        float y = 1 - (2 * completion - 1) * (2 * completion - 1);

        return new Vector3(x, lowerLeft.y + y * Height);
    }

    public float Duration = 3;
    public float SpawnFrequency = 3;

    public AudioClip Bounce;

    public void Throw(ItemByRows item)
    {
        Item i = ItemManager.main.Create(ItemManager.main.GetStateStructure(item));
        i.transform.localScale *= 3;
        float angle = Random.Range(-720, 720);
        float angle2 = Random.Range(-720, 720);

        TimeKeeper.AddFuncTimer(Duration, f =>
        {
            i.transform.position = GetPos(f);
            i.transform.localEulerAngles = Vector3.forward * Mathf.Lerp(angle, angle2, f);
        }).OnTimerEnd += () => Destroy(i.gameObject);
    }
    public void ThrowNext()
    {
        Throw(LevelMeta.main.Levels.Levels[itemIndex++].Target);
        itemIndex %= LevelMeta.main.Levels.Levels.Length;
    }
    float t = 0;
    int itemIndex;

    void Update()
    {
        t += Time.deltaTime;
        if (t > 1 / SpawnFrequency)
        {
            t = 0;
            ThrowNext();
            Sound.PlayWithDefaultVariation(Bounce);
        }
    }

    IEnumerator<float> Seq()
    {

        void appear(CanvasGroup c)
        {
            c.gameObject.SetActive(true);

            c.alpha = 0.5f;
            c.LeanAlpha(1, 0.1f).setEaseOutCubic();
            c.transform.localScale *= 0.8f;
            c.transform.LeanScale(c.transform.localScale / 0.8f, 0.2f).setEaseOutCubic();
        }

        VictoryText.gameObject.SetActive(false);
        ThanksText.gameObject.SetActive(false);
        Button.gameObject.SetActive(false);

        yield return -1;
        yield return -1;
        yield return -1;
        yield return Coroutines.WaitForSeconds(0.3f);
        CutoutTransition.main.TransitionIn(Vector3.zero, 1.5f);

        yield return Coroutines.WaitForSeconds(2f);
        appear(VictoryText);

        yield return Coroutines.WaitForSeconds(1f);
        appear(ThanksText);

         yield return Coroutines.WaitForSeconds(1f);
         ButtonF.Active = false;
         Button.gameObject.SetActive(true);
         

         yield return Coroutines.WaitForSeconds(0.2f);
         ButtonF.Active = true;


         ButtonF.Clicked += () => LevelMeta.main.LoadScene("Title");
    }

    void OnDrawGizmos()
    {
        return;
        Vector3 camSize = Camera.main.CamSize() * 0.5f;
        lowerLeft = Camera.main.transform.position.td() - camSize + new Vector3(-2, -2f);
        upperRight = Camera.main.transform.position.td() + new Vector3(camSize.x, -camSize.y) + new Vector3(2f, -2f);

        Gizmos.color = Color.green;
        for (float x = 0.05f; x <= 1; x += 0.05f)
        {
            Gizmos.DrawLine(GetPos(x - 0.05f), GetPos(x));
        }
    }
}
