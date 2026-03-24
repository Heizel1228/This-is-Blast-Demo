using UnityEngine;
using DG.Tweening;
using System.Collections.Generic;

public class GridManager : MonoBehaviour
{
    public static GridManager Instance;

    public List<Block> bottomBlocks = new List<Block>();

    public GridItem[,] grid;

    public int width = 8;
    public int height = 10;

    public GameObject blockPrefab;

    bool boardInitialized = false;

    [Header("Sort Role")]
    public bool sortRow = true;
    public bool sortWidth = false;
    public bool mixedColorSorting = false;
    bool boardBusy = false;

    [Header("Cell Size State")]
    public float cellWidth = 1.1f;
    public float cellHeight = 1.1f;
    public Transform boardOrigin;

    [Header("Blocks Count")]
    public int totalBlocks;
    public int destroyedBlocks;

    [Header("Pig Setting")]
    public GameObject pigPrefab;

    [Header("Debug")]
    [HideInInspector] public int Threshold = 3;

    void MakeInstance()
    {
        if (Instance == null)
        {
            //DontDestroyOnLoad(gameObject);
            Instance = this;
        }
        else if (Instance != null)
        {
            //Destroy(gameObject);
        }
    }

    void Awake()
    {
        MakeInstance();
    }

    public void ResolveBoard()
    {
        ApplyGravity();
        //SortBlocksByColor();
        //SpawnNewBlocks();
        UpdateBottomBlocks();
    }

    //Apply gravity on blocks
    void ApplyGravity()
    {
        if (boardBusy)
            return;

        for (int x = 0; x < width; x++)
        {
            int writeY = 0;

            for (int y = 0; y < height; y++)
            {
                GridItem item = grid[x, y];

                if (item == null)
                    continue;

                if (writeY != y)
                {
                    grid[x, writeY] = item;
                    grid[x, y] = null;

                    item.x = x;
                    item.y = writeY;

                    MoveItem(item);
                }

                writeY++;
            }

            // clear remaining upper cells (safety)
            for (int y = writeY; y < height; y++)
            {
                grid[x, y] = null;
            }
        }
    }

    // check board empty or not
    public bool IsBoardEmpty()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                GridItem item = grid[x, y];

                if (item == null)
                    continue;

                // ignore pig
                if (item is Pig)
                    continue;

                // if ANY block exists ¡÷ not empty
                if (item is Block)
                    return false;
            }
        }

        return true;
    }

    //Level Generater

    //base on cannon ammo and color
    public void GenerateBlocksFromLevel(LevelData level)
    {
        totalBlocks = 0;
        destroyedBlocks = 0;

        grid = new GridItem[width, height];

        List<BlockColor> ammoList = new List<BlockColor>();

        foreach (var cannon in level.cannons)
        {
            int totalAmmo = cannon.cannonCount * cannon.ammoPerCannon;

            for (int i = 0; i < totalAmmo; i++)
                ammoList.Add(cannon.color);
        }

        ShuffleFromDataList(ammoList);

        GenerateGroup(ammoList);

        ApplyGravity();
        UpdateBottomBlocks();

        TrySpawnPigs(level);
    }

    //Group up the same color blocks
    void GenerateGroup(List<BlockColor> colors)
    {
        int index = 0;

        while (index < colors.Count)
        {
            Vector2Int start = FindEmptyCell();

            if (start == new Vector2Int(-1, -1))
                break;

            int startX = start.x;
            int startY = start.y;

            int clusterSize = Random.Range(3, 8); // size of Group

            Queue<Vector2Int> queue = new Queue<Vector2Int>();
            queue.Enqueue(new Vector2Int(startX, startY));

            while (queue.Count > 0 && clusterSize > 0 && index < colors.Count)
            {
                Vector2Int pos = queue.Dequeue();

                if (pos.x < 0 || pos.x >= width || pos.y < 0 || pos.y >= height)
                    continue;

                if (grid[pos.x, pos.y] != null)
                    continue;

                if (index >= colors.Count)
                    break;

                BlockColor color = colors[index];

                SpawnBlock(pos.x, pos.y, color);

                index++;
                clusterSize--;

                queue.Enqueue(new Vector2Int(pos.x + 1, pos.y));
                queue.Enqueue(new Vector2Int(pos.x - 1, pos.y));
                queue.Enqueue(new Vector2Int(pos.x, pos.y + 1));
                queue.Enqueue(new Vector2Int(pos.x, pos.y - 1));
            }
        }
        if(GameManager.Instance.debugMode)
            Debug.Log("Blocks spawned: " + index + " / " + colors.Count);
    }
    Vector2Int FindEmptyCell()
    {
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (grid[x, y] == null)
                    return new Vector2Int(x, y);
            }
        }

        return new Vector2Int(-1, -1);
    }

    void SpawnBlock(int x, int y, BlockColor color)
    {
        totalBlocks++;

        GameObject newBlock = Instantiate(blockPrefab);
        newBlock.name = $"Block {color}, X: {x}, Y: {y}";

        Block block = newBlock.GetComponent<Block>();

        block.color = color;
        block.x = x;
        block.y = y;

        grid[x, y] = block;

        if (GameManager.Instance.debugMode)
            Debug.Log($"Spawn block {color} at {x},{y}");

        block.transform.position = GridToWorld(x, y);
    }

    void ShuffleFromDataList(List<BlockColor> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int rand = Random.Range(i, list.Count);

            BlockColor temp = list[i];
            list[i] = list[rand];
            list[rand] = temp;
        }
    }
    //Level Generater//

    /// <summary>
    /// Sort out the all of the blocks and sort them with Row, Width or max group
    /// </summary>
    public void SortBlocksByColor()
    {
        boardBusy = true;

        Dictionary<BlockColor, List<Block>> colorGroups = new Dictionary<BlockColor, List<Block>>();

        foreach (BlockColor color in System.Enum.GetValues(typeof(BlockColor)))
            colorGroups[color] = new List<Block>();

        // collect blocks
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (grid[x, y] != null)
                {
                    GridItem item = grid[x, y];
                    Block block = item as Block;
                    if(block != null)
                    {
                        colorGroups[block.color].Add(block);
                        grid[x, y] = null;
                    }
                }
            }
        }

        foreach (var group in colorGroups)
        {
            int index = 0;

            var blocks = group.Value;

            if (blocks.Count == 0)
                continue;

            bool useRow = sortRow;

            if (sortRow && sortWidth)
            {
                if (mixedColorSorting)
                    useRow = Random.value > 0.5f;
                else
                    useRow = sortRow;
            }

            //set the pos of each blocks group
            List<Vector2Int> positions = new List<Vector2Int>();

            if (useRow)
            {
                for (int y = 0; y < height; y++)
                    for (int x = 0; x < width; x++)
                        positions.Add(new Vector2Int(x, y));
            }
            else
            {
                for (int x = 0; x < width; x++)
                    for (int y = 0; y < height; y++)
                        positions.Add(new Vector2Int(x, y));
            }

            //place the block back
            foreach (var block in blocks)
            {
                while (index < positions.Count)
                {
                    Vector2Int pos = positions[index];
                    index++;

                    if (grid[pos.x, pos.y] == null)
                    {
                        PlaceBlock(block, pos.x, pos.y);
                        break;
                    }
                }
            }
        }

        boardBusy = false;

        ResolveBoard();
    }

    void PlaceBlock(Block block, int x, int y)
    {
        if (grid[x, y] != null)
        {
            Debug.LogWarning($"Grid collision at {x},{y} between {grid[x, y].name} and {block.name}");
        }

        if (grid[x, y] != null)
            Debug.LogWarning($"Grid collision at {x},{y}");

        grid[x, y] = block;

        block.x = x;
        block.y = y;

        Vector3 target = GridToWorld(x, y);

        block.transform.DOKill();  
        block.transform.position = target;

        if (GameManager.Instance.debugMode)
            Debug.Log($"Placing {block.name} -> Grid({x},{y}) World({GridToWorld(x, y)})");
    }

    //Spawn Pig
    void TrySpawnPigs(LevelData level)
    {
        if (!level.spawnPigBool)
            return;

        List<Block> allBlocks = new List<Block>();

        // collect all blocks
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                GridItem item = grid[x, y];

                if (item == null)
                    continue;

                Block block = item as Block;

                if (block != null)
                    allBlocks.Add(block);
            }
        }

        if (allBlocks.Count == 0)
            return;

        // shuffle
        for (int i = 0; i < allBlocks.Count; i++)
        {
            int rand = Random.Range(i, allBlocks.Count);
            var temp = allBlocks[i];
            allBlocks[i] = allBlocks[rand];
            allBlocks[rand] = temp;
        }

        int spawnCount = Mathf.Min(level.numberOfPig, allBlocks.Count);

        for (int i = 0; i < spawnCount; i++)
        {
            Block block = allBlocks[i];

            if (block != null && !block.spawnPig)
            {
                block.spawnWithPig();
            }
        }

        if (GameManager.Instance.debugMode)
            Debug.Log("Spawn pigs: " + spawnCount);
    }

    //Use for bottom board target for all of the cannons
    public void UpdateBottomBlocks()
    {
        bottomBlocks.Clear();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                GridItem item = grid[x, y];

                if (item == null)
                    continue;

                if (item is Pig)
                    continue;

                Block block = item as Block;

                if (block != null)
                {
                    bottomBlocks.Add(block);
                    break;
                }
            }
        }
    }

    //Apply Gravity use with dotween 
    void MoveItem(GridItem item)
    {
        Vector3 target = GridToWorld(item.x, item.y);
        item.transform.DOKill(true);
        item.transform.DOMove(target, 0.25f).SetEase(Ease.OutQuad);
    }

    public void ResetAllTargets()
    {
        foreach (var block in bottomBlocks)
        {
            if (block != null)
            {
                block.isTargeted = false;
            }
        }
    }

    public Vector3 GridToWorld(int x, int y)
    {
        return boardOrigin.position + new Vector3(
            x * cellWidth,
            y * cellHeight,
            0
        );
    }

    public void OnBlockDestroyed()
    {
        destroyedBlocks++;

        GameManager.Instance.UpdateProgress();

        ClearUnreachableBlocks();
    }

    //Debug function
    public void DebugCheckGrid()
    {
        int count = 0;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (grid[x, y] != null)
                    count++;
            }
        }

        //Debug.Log("Grid count = " + count);
    }

    public void RemoveFromGrid(GridItem item)
    {
        if (item == null) return;

        if (item.x < 0 || item.x >= width || item.y < 0 || item.y >= height)
            return;

        if (grid[item.x, item.y] == item)
        {
            grid[item.x, item.y] = null;
        }

        item.x = -1;
        item.y = -1;
    }

    public void ClearGrid()
    {
        Debug.Log("Clearing Grid...");

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                GridItem item = grid[x, y];

                if (item != null)
                {
                    Destroy(item.gameObject);
                    grid[x, y] = null;
                }
            }
        }

        bottomBlocks.Clear();
    }

    public void ClearUnreachableBlocks()
    {

        Dictionary<BlockColor, List<Block>> blockMap = new Dictionary<BlockColor, List<Block>>();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                GridItem item = grid[x, y];

                if (item == null)
                    continue;

                Block block = item as Block;
                if (block == null)
                    continue;

                if (!blockMap.ContainsKey(block.color))
                    blockMap[block.color] = new List<Block>();

                blockMap[block.color].Add(block);
            }
        }

        foreach (var pair in blockMap)
        {
            BlockColor color = pair.Key;
            List<Block> blocks = pair.Value;

            if (blocks.Count > Threshold)
                continue;

            if (CannonGridManager.Instance.HasCannonWithColor(color))
                continue;

            Debug.Log($"Auto clearing color: {color}");

            List<Block> toDestroy = new List<Block>(blocks);

            foreach (var block in toDestroy)
            {
                if (block != null)
                {
                    block.DestroyBlock();
                }
            }
        }
    }

    //Debug function //
}
