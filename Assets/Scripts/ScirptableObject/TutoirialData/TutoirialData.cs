using UnityEngine;

public enum TutorialTargetType
{
    AnyCannon,
    CannonColor,
    AnyBottomBlock,
    BlockOfColor,
    SpecificCannon
}

[System.Serializable]
public class TutoirialStepData
{
    public TutorialTargetType targetType;
    public BlockColor color;
    public int SpecificCannonGridX;
    public int SpecificCannonGridY;

    [Header("Visual")]
    public int SpotlighSize;

    [Header("Tutorial Require Step")]
    public int requireStep;

    [Space(2)]
    [Header("Text State")]
    public bool needTutorialUI;
    [Space(2)]
    public string belowMessage;
    public bool belowMessagePlacement;
    [Space(2)]
    public string Tutorial_PlaneTopMessage;
    public bool Tutorial_PlaneTopMessagePlacement;
    [Space(2)]
    public string Tutorial_PlaneBottomMessage;
    public bool Tutorial_PlaneBottomMessagePlacement;

    [Space(2)]
    [Header("Image State")]
    public Sprite fingerPointImage;
    public bool needFingerPointImage;
    public Vector2 uiOffset;
    /*
    [Header("Behavior")]
    public bool waitForClick;      
    public bool autoProceed;        
    public float autoDelay;    
    */
}

[CreateAssetMenu(fileName = "TutoirialData", menuName = "Scriptable Objects/TutoirialData")]
public class TutoirialData : ScriptableObject
{
    public TutoirialStepData[] tutoirialData;
}
