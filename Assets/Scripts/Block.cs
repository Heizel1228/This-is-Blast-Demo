using UnityEngine;
public enum BlockColor
{
    Red,
    Blue,
    Green,
    Yellow
}

public class Block : GridItem
{
    public BlockColor color;

    public bool isTargeted = false;

    public GameObject cubeOject;

    [Header("Pig Pig")]
    public bool spawnPig;
    private Pig pigRef;
    public GameObject pigObj;

    public override void OnHit(Cannon cannon)
    {
        if (!spawnPig)
            DestroyBlock();
        else
            DestroyWithPig(cannon);
    }

    public void DestroyBlock()
    {
        Destroy(gameObject);
    }

    void DestroyWithPig(Cannon cannon)
    {
        pigRef.Hit(cannon);
    }

    void Start()
    {
        Renderer renderer = GetComponentInChildren<Renderer>();

        if (!spawnPig)
        {
            switch (color)
            {
                case BlockColor.Red:
                    renderer.material.color = Color.red;
                    break;

                case BlockColor.Blue:
                    renderer.material.color = Color.blue;
                    break;

                case BlockColor.Green:
                    renderer.material.color = Color.green;
                    break;

                case BlockColor.Yellow:
                    renderer.material.color = Color.yellow;
                    break;
            }
        }
    }

    public void spawnWithPig()
    {
        spawnPig = true;
        pigRef = GetComponent<Pig>();

        cubeOject.SetActive(false);
        pigObj.SetActive(true);

        pigRef.Init(this);
    }
    
    private void OnDestroy()
    {
        GridManager.Instance.OnBlockDestroyed();
    }
    
}
