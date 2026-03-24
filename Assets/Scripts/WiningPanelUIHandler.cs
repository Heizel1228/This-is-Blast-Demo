using UnityEngine;
using TMPro;
using Cysharp.Threading.Tasks;
using UnityEngine.UI;

public class WiningPanelUIHandler : MonoBehaviour
{
    public static WiningPanelUIHandler instance;

    [Header("MainLevel UI Element")]
    public TMP_Text mainlevelText;

    [Header("Winning UI Element")]
    public TMP_Text totalCoinText;
    [SerializeField] private int currentCoin = 300;
    public int totalCoin = 300;
    public TMP_Text levelText;
    public TMP_Text wonCoinText;
    public TMP_Text nextFeatureText;

    public TMP_Text haveWonText;
    public TMP_Text victoryText;

    [Header("Lose UI Element")]
    public TMP_Text loseLevelText;

    [Header("UI Particle")]
    public ParticleSystem coinPopPs;
    public ParticleSystem blastRainbow;

    [Header("Fill Image State")]
    public Image fillImage;
    [SerializeField] private Image fillImageBG;
    [SerializeField] private Image fillImageWhiteFlash;
    public TMP_Text fillImageText;

    private float currentFill = 0f;
    private float totalFill = 0f;

    [Header("Anim")]
    [SerializeField] private Animator am;

    private void Awake()
    {
        instance = this;
        fillImage.fillAmount = 0f;
        fillImageText.text = "0 %";
    }

    public void AddtotalCoin(int value)
    {
        totalCoin += value;
    }

    public void AddTotoalFill(float value)
    {
        //Used for 33.3 % each round unlock feature +1 to 100%
        if (GameManager.Instance.currentLevelIndex == 6)
        {
            totalFill += value;
            totalFill += 1;
        }
        else
            totalFill += value;

    }

    //Fill Image Animation
    public void ApplyTotalFillDatatoUI()
    {
        AnimateFillImage().Forget();
    }
    private async UniTaskVoid AnimateFillImage()
    {
        float elapsedTime = 0f;

        while (elapsedTime < 1)
        {
            elapsedTime += Time.deltaTime;

            float interpolatedPoints = Mathf.Round(Mathf.Lerp(currentFill, totalFill, elapsedTime / 1f));

            UpdatePointsFillImage(interpolatedPoints);

            await UniTask.Yield();
        }

        currentFill = totalFill;
        UpdatePointsFillImage(currentFill);
    }

    private void UpdatePointsFillImage(float value)
    {
        fillImage.fillAmount = value / 100;
        fillImageText.text = $"{value.ToString()} %";

        if(fillImage.fillAmount == 1)
        {
            AnimateFillFull().Forget();
        }
    }

    private async UniTaskVoid AnimateFillFull()
    {
        await UniTask.WaitForSeconds(0.5f);

        am.Play("Flashing");
        blastRainbow.Play(true);
        nextFeatureText.text = "UNLOCKED!";
        fillImageText.text = "";
    }

    //Fill Image Animation //

    // Text Animiation
    public void ApplyTotoalCoinDataToUI()
    {
        AnimatePoints().Forget();
    }

    private async UniTaskVoid AnimatePoints()
    {
        float elapsedTime = 0f;

        while (elapsedTime < .5)
        {
            elapsedTime += Time.deltaTime;

            int interpolatedPoints = Mathf.RoundToInt(Mathf.Lerp(currentCoin, totalCoin, elapsedTime / .5f));
            UpdatePointsText(interpolatedPoints);

            await UniTask.Yield();
        }

        currentCoin = totalCoin;
        UpdatePointsText(currentCoin);
    }

    private void UpdatePointsText(int value)
    {
        totalCoinText.text = value.ToString();
    }

    // Text Animiation //

    // Update unlock function image and state
    public void UpdateFeatureImage(Sprite updateImage)
    {
        currentFill = 0f;
        totalFill = 0f;
        fillImageText.text = "0 %";
        fillImage.fillAmount = 0;
        nextFeatureText.text = "NEXT FEATURE";
        fillImage.sprite = updateImage;
        fillImageBG.sprite = updateImage;
        fillImageWhiteFlash.sprite = updateImage;
    }

    //when finish game
    public void LevelComplete()
    {
        victoryText.text = "THX FOR PLAYINMG !";
        haveWonText.text = "YOU COMPLETE THE GAME !";
        victoryText.fontSize = 22.8f;
        haveWonText.fontSize = 28.3f;

        levelText.gameObject.SetActive(false);
    }


    public void AddCoinAndApplyImmediately(int value)
    {
        totalCoin += value;
        ApplyTotoalCoinDataToUI();
    }

    public void CallUICoinPopPs()
    {
        coinPopPs.Play(true);
    }
}
