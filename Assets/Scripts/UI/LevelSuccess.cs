using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelSuccess : MonoBehaviour
{
    public TextMeshProUGUI SuccessText, MoneyCounter;

    public CanvasGroup SuccessScreen, FailureScreen, ScoreScreen;

    public CanvasGroup alpha;
    public Image Panel;

    public Color successColor = Color.yellow;
    public Color failureColor = Color.red;
    public Color normalColour = Color.grey;

    public ThreeStarDisplay Stars;


    public CursorButtonGroup Buttons;
    public UIButton Next, Restart, Exit;

    public CanvasGroup NewBest;

    public AudioClip Success, Failure, Tick;
    public Coroutine Show(bool success, bool best)
    {
        return Coroutines.RunCoroutine(Sequence(success, best).CancelWith(gameObject));
    }
    public IEnumerator<float> Sequence(bool success, bool best)
    {
        yield return Coroutines.WaitForSeconds(0.3f);

        SuccessText.text = success ? "Victory!" : "Failure";

        SuccessScreen.gameObject.SetActive(true);

        Sound.sound.enabled = false;
        TimeKeeper.AddFuncTimer(0.2f, f => {
            Sound.sound.main.volume = f;

            if (Sound.sound.mainOverlayer != null) Sound.sound.mainOverlayer.volume = f;
        }, 1, 0);

        Sound.Play(success ? Success : Failure);
        gameObject.SetActive(true);
        alpha.alpha = 0.5f;
        alpha.LeanAlpha(1, 0.1f).setEaseOutCubic();
        transform.position += Vector3.up * 2;
        transform.LeanMove(transform.position + Vector3.down * 2, 0.1f).setEaseOutCubic();

        transform.localScale *= 1.1f;
        transform.LeanScale(transform.localScale / 1.1f, 0.1f).setEaseOutCubic();

        Panel.color = success ? successColor : failureColor;

        yield return Coroutines.WaitForSeconds(0.1f);

        yield return Coroutines.WaitForSeconds(2f);


        TimeKeeper.AddFuncTimer(0.5f, f =>
        {
            Sound.sound.main.volume = f;

            if (Sound.sound.mainOverlayer != null) Sound.sound.mainOverlayer.volume = f;
        }, 0, 1);

        void changeScreen(CanvasGroup to)
        {
            Color start = Panel.color;
            TimeKeeperReal.AddFuncTimer(0.2f, f =>
            {
                Panel.color = Color.Lerp(start, normalColour, f);
            });

            SuccessScreen.LeanAlpha(0, 0.2f).setEaseOutCubic();
            to.gameObject.SetActive(true);
            to.alpha = 0;
            to.LeanAlpha(1, 0.2f).setEaseOutCubic();

            SuccessScreen.transform.LeanMove(SuccessScreen.transform.position + Vector3.left * 2, 0.2f).setEaseOutCubic();
            to.transform.position += Vector3.right * 2;
            to.transform.LeanMove(to.transform.position + Vector3.left * 2, 0.2f).setEaseOutCubic();
        }

        changeScreen(success ? ScoreScreen : FailureScreen);
        MoneyCounter.text = "You saved: $0";

        Stars.Init(LevelMeta.main.CurData, 0);

        yield return Coroutines.WaitForSeconds(0.2f);

        if (success)
        {


            float moneySaved = LevelManager.main.Money;

            float lastMoney = 0;
            void setText(float proportion)
            {
                float money = Mathf.RoundToInt(moneySaved * proportion);

                Stars.AnimateCompletion(money);

                lastMoney = money;

                MoneyCounter.text = "You saved: $" + money.ToString();
            }

            float increment = 5;
            float cur = 0;
            yield return TimeKeeperReal.MECCustomTween(3, t =>
            {
                float val = Mathf.FloorToInt(LeanTween.easeOutQuad(0, 1, t) * moneySaved / increment);
               
                if (val != cur || t == 1)
                {
                    Sound.Play(Tick);
                    cur = val;
                }
                setText(LeanTween.easeOutCubic(0, 1, t));
            });

            if (best)
            {
                yield return Coroutines.WaitForSeconds(0.5f);

                NewBest.gameObject.SetActive(true);
                NewBest.alpha = 0.5f;
                NewBest.LeanAlpha(1, 0.1f).setEaseOutCubic();

                NewBest.transform.localScale *= 0.9f;
                NewBest.transform.LeanScale(NewBest.transform.localScale / 0.9f, 0.1f).setEaseOutCubic();

                yield return Coroutines.WaitForSeconds(0.5f);
            }
        }

        yield return Coroutines.WaitForSeconds(2f);
        Sound.sound.enabled = true;

        Buttons.Show();

        // yield return Coroutines.WaitForSeconds(2f);

        // if (gameObject != null)
        // {
        //     alpha.LeanAlpha(0, 0.2f).setEaseInCubic();
        //     alpha.transform.LeanMove(alpha.transform.position + Vector3.up * 2, 0.2f).setEaseInCubic();
        //     alpha.transform.LeanScale(alpha.transform.localScale * 0.8f, 0.2f).setEaseInCubic();
        // }
    }
}
