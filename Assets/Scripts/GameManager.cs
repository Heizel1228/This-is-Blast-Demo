using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public LevelData[] levels;

    public int currentLevelIndex = 0;

    [Header("Level Setting")]
    public int coinAddEachRound = 10;
    public float fillImageAddEachRound = 25f;
    [SerializeField] private bool gameStart = false;


    [Space(2)]
    public bool cannonHideInBox = false;

    [Space(2)]
    public GameObject pigPopCoinPrefab;


    [Header("Win PopUp Plane")]
    public GameObject winPlane;

    [Header("Lose PopUp Plane")]
    public GameObject LosePlane;

    [Header("Level Slider")]
    public Slider progressSlider;

    [Header("Debug Mode")]
    public bool debugMode = false;

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        WinPlaneOnOff(false);

        LoadLevel(currentLevelIndex);

        InvokeRepeating("CheckLoseCondition", 1f, 2f);
    }


    public void LoadLevel(int index)
    {
        gameStart = true;

        LevelData level = levels[index];

        CalculateBoradHeightWidth(level);

        GridManager.Instance.GenerateBlocksFromLevel(level);
        CannonGridManager.Instance.GenerateCannons(level);

        GridManager.Instance.SortBlocksByColor();
        GridManager.Instance.UpdateBottomBlocks();

        if(level.tutoirialData != null)
        {
            TutorialSpotlight.Instance.StartTutorial(level.tutoirialData);
        }
    }

    //Calculate the size of the borad 
    void CalculateBoradHeightWidth(LevelData level)
    {
        GridManager.Instance.width = level.boardWidth;

        int totalBlocks = 0;

        foreach (var cannon in level.cannons)
        {
            totalBlocks += cannon.cannonCount * cannon.ammoPerCannon;
        }

        int height = Mathf.CeilToInt((float)totalBlocks / level.boardWidth);

        GridManager.Instance.height = height;
        GridManager.Instance.grid = new GridItem[level.boardWidth, height];
    }

    public void NextLevel()
    {
        progressSlider.value = 0;
        WinPlaneOnOff(false);

        currentLevelIndex++;

        UpdateFeatureImage(currentLevelIndex);


        if (currentLevelIndex == 1)
            UnLockSlots(true);

        if (currentLevelIndex >= levels.Length)
        {
            Debug.Log("GAME COMPLETE!");
            return;
        }

        Debug.Log("Loading Level: " + (currentLevelIndex));

        LoadLevel(currentLevelIndex);
    }

    public void CheckLevelComplete()
    {
        GridManager.Instance.DebugCheckGrid();

        if (GridManager.Instance.IsBoardEmpty())
        {
            Debug.Log("LEVEL COMPLETE!");

            //NextLevel();
            WinPlaneOnOff(true);
        }
    }

    //Btn Event
    public void CallHomeBtn()
    {
        Debug.Log("Home Btn Called");
    }

    public void WinPlaneOnOff(bool value)
    {
        winPlane.SetActive(value);
        if(value)
            WiningPanelUIHandler.instance.blastRainbow.Play(true);

        if (value)
        {
            WiningPanelUIHandler.instance.wonCoinText.text = coinAddEachRound.ToString();
            WiningPanelUIHandler.instance.AddtotalCoin(coinAddEachRound);
            WiningPanelUIHandler.instance.AddTotoalFill(fillImageAddEachRound);
            WiningPanelUIHandler.instance.levelText.text = $"Level {currentLevelIndex + 1}";
            WiningPanelUIHandler.instance.mainlevelText.text = $"Level {currentLevelIndex + 2}";
        }

        gameStart = !value;

        if (!gameStart)
            CancelInvoke();
        else
            InvokeRepeating("CheckLoseCondition", 1f, 2f);
    }
    
    //Call with Btn Event
    public void CallNextLevel()
    {
        NextLevel();
    }

    //Unlock More slots
    public void UnLockSlots(bool value)
    {
        CannonGridManager.Instance.unlockLeftSlot = value;
        CannonGridManager.Instance.unlockRightSlot = value;
        CannonGridManager.Instance.ActiveLockedSlots();
    }

    /// <summary>
    /// level index start from 0,so if level 5 need image, index = 4
    /// </summary>
    /// <param name="index"></param>
    public void UpdateFeatureImage(int index)
    {
        LevelData level = levels[index];
        
        if (index == 0)
        {
            fillImageAddEachRound = 25;

            WiningPanelUIHandler.instance.victoryText.text = "VICTORY!";
            WiningPanelUIHandler.instance.haveWonText.text = "YOU'VE WON";
        }
        if(index == 4)
        {
            //if(level.FeatureImage != null)
            WiningPanelUIHandler.instance.UpdateFeatureImage(level.FeatureImage);
        }

        if (index == 7)
        {
            WiningPanelUIHandler.instance.UpdateFeatureImage(level.FeatureImage);
            cannonHideInBox = true;
        }

        if(index == 8)
        {

            fillImageAddEachRound = 12.5f;
        }
    
        if(index == 14)
        {
            WiningPanelUIHandler.instance.UpdateFeatureImage(level.FeatureImage);
        }

        if (index == 19)
        {
            WiningPanelUIHandler.instance.LevelComplete();
        }
        
    }
    public void UpdateProgress()
    {
        if (GridManager.Instance.totalBlocks == 0)
            return;


        float progress = (float)GridManager.Instance.destroyedBlocks / GridManager.Instance.totalBlocks;

        progressSlider.value = progress;
    }

    //Called at Invoke
    public void CheckLoseCondition()
    {
        if (CannonGridManager.Instance.IsMerging())
            return;

        //Debug.Log("Checking Lose Condition");

        if (CannonGridManager.Instance.AreAllReadySlotsFull() && !CannonGridManager.Instance.HasAnyValidMove())
        {
            Debug.Log("PLAYER LOSE");
            LosePlaneOnOff(true);
        }
    }

    //Btn Event
    public void CallResetGame()
    {
        RestartLevelSoft().Forget();
    }

    // Board Reset function
    public async UniTaskVoid RestartLevelSoft()
    {
        Debug.Log("Soft Restart");

        // clear cannons
        foreach (var cannon in FindObjectsOfType<Cannon>())
        {
            if (cannon.isLinked)
            {
                cannon.DestroyLinkLine();
            }
            Destroy(cannon.gameObject);
        }

        // clear bullets
        foreach (var bullet in FindObjectsOfType<Bullet>())
        {
            Destroy(bullet.gameObject);
        }

        // clear grid
        GridManager.Instance.ClearGrid();

        LosePlaneOnOff(false);

        await UniTask.Yield();

        // regenerate level
        GameManager.Instance.LoadLevel(GameManager.Instance.currentLevelIndex);
    }

    // Board Reset function //

    public void LosePlaneOnOff(bool value)
    {
        LosePlane.SetActive(value);
        gameStart = !value;
    }
}
