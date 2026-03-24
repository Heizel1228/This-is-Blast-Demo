using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;

public class TutorialSpotlight : MonoBehaviour
{
    public Material mat;

    public GameObject spotlighObj;

    [Space(5)]
    [Header("Tutorial Lock")]
    public bool tutorialActive = true;
    public Transform currentTarget;

    [Header("FocusPoint State")]
    [Header("FocusPoint Size")]
    public float focusPoint_Small = 0.05f;
    public float focusPoint_Mid = 0.1f;
    public float focusPoint_Big = 0.2f;

    public static TutorialSpotlight Instance;

    HashSet<Transform> usedTargets = new HashSet<Transform>();
    private int currentStepProgress = 0;

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        //FocusOnWorld(target.transform);
        TurnOnOffSpotlight(false);
    }

    int stepIndex = 0;
    public List<TutoirialStepData> steps;

    /// <summary>
    /// Tutorial Target Clicked Function
    /// </summary>
    /// <param name="clickedTarget"></param>
    public void OnTargetClicked(Cannon clickedTarget)
    {
        var step = steps[stepIndex];

        // if (clickedTarget.transform != currentTarget)
        //   return;

        Debug.Log($"clicked on object {clickedTarget}");

        if(step.targetType != TutorialTargetType.SpecificCannon)
        {
            //if target already clicked, ignore it
            if (usedTargets.Contains(clickedTarget.transform))
                return;
        }

        //if is not valid Target, ignore it
        if (!IsValidTarget(clickedTarget))
        {
            return;
        }

        //mark the target as clicked
        usedTargets.Add(clickedTarget.transform);

        currentStepProgress++;

        Debug.Log($"Tutorial progess : {currentStepProgress} / {step.requireStep}");

        //Done Tutorial
        if (currentStepProgress >= step.requireStep)
        {
            NextStep();
            return;
        }

        Transform nextTarget = FindTarget(step);

        if(nextTarget != null)
        {
            currentTarget = nextTarget;
            TutorialUI.Instance.SetPositionNearTarget(currentTarget, step.uiOffset);
            FocusOnWorld(currentTarget, step).Forget();
        }
        
    }

    //reset tutorial UI setting
    private void NextStep()
    {
        stepIndex++;

        if (stepIndex >= steps.Count)
        {
            //EndTutorial();
            tutorialActive = false;
            TurnOnOffSpotlight(false);
            TutorialUI.Instance.OnOffTutorialPlane(false);
            TutorialUI.Instance.needTutorialUI = false;
            TutorialUI.Instance.needmessageText = false;
            TutorialUI.Instance.needFingerPoint = false;

            cts?.Cancel();
            return;
        }

        LoadStep(steps[stepIndex]).Forget();
    }


    //Look for tutorial object
    Transform FindTarget(TutoirialStepData step)
    {
        List<Transform> candidates = GetAllValidTargets(step);

        foreach (var t in candidates)
        {
            if (!usedTargets.Contains(t))
                return t;
        }

        return null; // no more available
    }

    //Look for muiltply tutorial step
    List<Transform> GetAllValidTargets(TutoirialStepData step)
    {
        List<Transform> result = new List<Transform>();

        switch (step.targetType)
        {
            case TutorialTargetType.CannonColor:
                {
                    Cannon[] cannons = FindObjectsOfType<Cannon>();

                    foreach (var c in cannons)
                    {
                        if (c.color == step.color)
                            result.Add(c.transform);
                    }
                    break;
                }

            case TutorialTargetType.AnyCannon:
                {
                    Cannon[] cannons = FindObjectsOfType<Cannon>();

                    foreach (var c in cannons)
                        result.Add(c.transform);
                    break;
                }
            case TutorialTargetType.AnyBottomBlock:
                {
                    foreach (var block in GridManager.Instance.bottomBlocks)
                    {
                        result.Add(block.transform);
                    }
                    break;
                }
            case TutorialTargetType.BlockOfColor:
                {
                    foreach (var block in GridManager.Instance.bottomBlocks)
                    {
                        if (block != null && block.color == step.color)
                        {
                            result.Add(block.transform);
                        }
                    }
                    break;
                }
            case TutorialTargetType.SpecificCannon:
                {
                    result.Add(CannonGridManager.Instance.cannonGrid[step.SpecificCannonGridX, step.SpecificCannonGridY].transform);
                    break;
                }
        }

        return result;
    }


    //Loading 
    public void StartTutorial(TutoirialData data)
    {
        steps.Clear();

        foreach (var step in data.tutoirialData)
        {
            steps.Add(step);
        }

        if (steps.Count == 0)
        {
            tutorialActive = false;
            return;
        }

        stepIndex = 0;
        tutorialActive = true;

        LoadStep(steps[0]).Forget();
    }

    CancellationTokenSource cts;

    //Check this each levelData do it have TutorialData
    public async UniTask LoadStep(TutoirialStepData step)
    {
        cts?.Cancel();
        cts = new CancellationTokenSource();

        currentStepProgress = 0;
        usedTargets.Clear();

        TutorialUI.Instance.Show(step);

        Transform target = null;

        await UniTask.WaitUntil(() =>
        {
            target = FindTarget(step);
            return target != null;
        }, cancellationToken: cts.Token);

        currentTarget = target;

        FocusOnWorld(currentTarget, step).Forget();
    }

    /// <summary>
    /// double check is the tutorial target valid
    /// </summary>
    /// <param name="obj"></param>
    /// <returns></returns>
    public bool IsValidTarget(Component obj)
    {
        var step = steps[stepIndex];

        switch (step.targetType)
        {
            case TutorialTargetType.AnyCannon:
                return obj is Cannon;

            case TutorialTargetType.CannonColor:
                return obj is Cannon c && c.color == step.color && c.transform == currentTarget;

            case TutorialTargetType.AnyBottomBlock:
                return obj is Block;

            case TutorialTargetType.BlockOfColor:
                return obj is Block b && b.color == step.color;
            case TutorialTargetType.SpecificCannon:
                {
                    var targetCannon = CannonGridManager.Instance.cannonGrid[step.SpecificCannonGridX, step.SpecificCannonGridY];

                    if (targetCannon == null)
                    {
                        Debug.LogWarning("Target cannon is NULL at grid position!");
                        return false;
                    }
                    return obj is Cannon ca && ca == targetCannon;
                }
        }

        return false;
    }


    /// <summary>
    /// Use on GameObject , Size Setting : int 0 = small, int 1 = mid, int 2 = big
    /// </summary>
    /// <param name="worldTarget"></param>
    public async UniTask FocusOnWorld(Transform worldTarget, TutoirialStepData data)
    {
        int FocusPointSize = data.SpotlighSize;
        TutorialUI.Instance.OnOffFingerPoint(false);

        if(currentStepProgress == 0)
            await UniTask.WaitForSeconds(0.3f);

        TutorialUI.Instance.SetPositionNearTarget(currentTarget, data.uiOffset);

        TurnOnOffSpotlight(true);

        Vector3 screenPos = Camera.main.WorldToScreenPoint(worldTarget.position);
        FocusPointSizeSet(FocusPointSize);

        Vector2 viewportPos = new Vector2(
            screenPos.x / Screen.width,
            screenPos.y / Screen.height
        );

        mat.SetVector("_Center", viewportPos);

        if (data.needFingerPointImage)
        {
            TutorialUI.Instance.needFingerPoint = true;
            TutorialUI.Instance.fingerPointImg.sprite = data.fingerPointImage;
            TutorialUI.Instance.OnOffFingerPoint(true);
        }
    }

    /// <summary>
    /// int 0 = small, int 1 = mid, int 2 = big
    /// </summary>
    /// <param name="value"></param>
    public void FocusPointSizeSet(int value)
    {
        if(value < 0 || value > 2)
        {
            Debug.LogWarning("Invail Size, Size set to Default");
            mat.SetFloat("_Radius", focusPoint_Mid);
            return;
        }

        if (value == 0)
            mat.SetFloat("_Radius", focusPoint_Small);
        if (value == 1)
            mat.SetFloat("_Radius", focusPoint_Mid);
        if (value == 2)
            mat.SetFloat("_Radius", focusPoint_Big);
    }

    // Tutorial Spotlight
    public void TurnOnOffSpotlight(bool value)
    {
        spotlighObj.SetActive(value);

        if (TutorialUI.Instance.needmessageText)
        {
            TutorialUI.Instance.OnOffUI(value);
        }

        if(TutorialUI.Instance.needFingerPoint)
            TutorialUI.Instance.OnOffFingerPoint(value);


        if (TutorialUI.Instance.needTutorialUI)
        {
            TutorialUI.Instance.OnOffTutorialPlane(value);
        }
    }
}
