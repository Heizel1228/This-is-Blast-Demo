using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class CannonColorData
{
    public BlockColor color;
    public int cannonCount;
    public int ammoPerCannon = 20;
}

[CreateAssetMenu(fileName = "LevelData", menuName = "Level Design/LevelData")]
public class LevelData : ScriptableObject
{
    public int boardWidth = 8;

    public CannonColorData[] cannons;

    public TutoirialData tutoirialData;

    [Header("Spawn With Some Pig")]
    public int numberOfPig;
    public bool spawnPigBool;

    [Header("Link Cannon Mode")]
    public bool linkCannonMode;
    public int setLinkCannonPairNum;

    [Header("UnlockFeature Obj")]
    public Sprite FeatureImage;
}
