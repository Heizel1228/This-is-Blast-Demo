using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;

public class CannonGridManager : MonoBehaviour
{
    [Header("Cannon Grid State")]
    public int width = 3;
    public int height = 3;

    public Cannon[,] cannonGrid;

    [Header("Cannon Spawn State")]
    public Cannon cannonPrefab;
    //0 Left slot, 1 Middle slot, 2 Right slot
    public CannonFireSlot[] readyFireSlots;
    int nextSlotIndex = 0;

    public Transform spawnOrigin;

    //Unlock Slots State
    [Header("Unlock Slots State")]
    public bool unlockLeftSlot = false;
    public bool unlockRightSlot = false;

    public static CannonGridManager Instance;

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

    void Start()
    {
        //cannonGrid = new Cannon[width, height];

        //SpawnCannons();
    }

    //Click on cannon
    public void SelectCannon(Cannon cannon)
    {
        if (cannon == null)
            return;

        int x = cannon.gridX;
        int y = cannon.gridY;

        if (cannon.isLinked)
        {
            Cannon other = cannon.linkedCannon;

            if (!CanFitLinkedCannons())
            {
                Debug.Log("Not enough space for linked cannons");
                return;
            }

            int otherX = other.gridX;
            int otherY = other.gridY;

            cannonGrid[x, y] = null;
            cannonGrid[otherX, otherY] = null;

            ShiftColumnForward(x);
            ShiftColumnForward(otherX);

            MoveLinkedCannons(cannon, other);
            return;
        }

        // Remove the selected cannon from the grid
        cannonGrid[x, y] = null;

        if (GameManager.Instance.debugMode)
            Debug.Log("Selected cannon at: " + x + "," + y);

        if (isReadySlotFull(x))
        {
            Debug.Log("Slots full");
            return;
        }

        ShiftColumnForward(x);
        SendToReadySlot(cannon);
    }

    //Move cannon forward in cannon gird
    void ShiftColumnForward(int column)
    {
        int writeRow = 0;

        for (int y = 0; y < height; y++)
        {
            Cannon cannon = cannonGrid[column, y];

            if (GameManager.Instance.debugMode)
                Debug.Log($"X : {column}, Y: {y}");
            //Debug.Log($"Cannon : {cannon}, X :{cannon.gridX}, Y : {cannon.gridY}");

            if (cannon != null)
            {
                //Debug.Log("Cannon != null");

                if (writeRow != y)
                {
                    if (GameManager.Instance.debugMode)
                        Debug.Log($"writeRow != y, writeRow : {writeRow}, y : {y}");

                    cannonGrid[column, writeRow] = cannon;
                    cannonGrid[column, y] = null;

                    cannon.SetGridPosition(column, writeRow);
                }

                writeRow++;
            }
        }
    }

    //Set cannon to ready fire slot
    void SendToReadySlot(Cannon cannon)
    {
        int column = cannon.gridX;

        //var activeSlots = GetActiveReadySlots();

        int slotIndex = FindAvailableSlot(column);

        if (slotIndex == -1)
        {
            Debug.Log("Ready slots full");
            return;
        }

        cannon.gridX = -1;
        cannon.gridY = -1;

        if (GameManager.Instance.debugMode)
            Debug.Log("Sending cannon to slot " + slotIndex);

        readyFireSlots[slotIndex].SetCannon(cannon, slotIndex);
    }

    //Merging Cannon

    bool isMerging = false;

    public bool IsMerging()
    {
        return isMerging;
    }

    //Check all slot around
    public void CheckMergeAround(int index)
    {
        CheckMergeAt(index);       // center is this
        CheckMergeAt(index - 1);   // center is left
        CheckMergeAt(index + 1);   // center is right
    }

    public void CheckMergeAt(int index)
    {
        // check left and right
        if (index <= 0 || index >= readyFireSlots.Length - 1)
            return;

        var left = readyFireSlots[index - 1].activeCannon;
        var center = readyFireSlots[index].activeCannon;
        var right = readyFireSlots[index + 1].activeCannon;


        // check null
        if (left == null || center == null || right == null)
            return;

        // check same color
        if (left.color != center.color || center.color != right.color)
            return;

        //check linked
        if (left.isLinked || center.isLinked || right.isLinked)
            return;

        MergeCannons(index - 1, index, index + 1).Forget();
    }

    async UniTaskVoid MergeCannons(int leftIndex, int centerIndex, int rightIndex)
    {
        if (isMerging) return;
        isMerging = true;

        var left = readyFireSlots[leftIndex].activeCannon;
        var center = readyFireSlots[centerIndex].activeCannon;
        var right = readyFireSlots[rightIndex].activeCannon;

        if (left == null || center == null || right == null)
        {
            isMerging = false;
            return;
        }

        if (left.ammo <=0 || center.ammo <= 0 || right.ammo <= 0)
        {
            isMerging = false;
            return;
        }

        left.StopAllActions();
        center.StopAllActions();
        right.StopAllActions();

        GridManager.Instance.ResetAllTargets();

        int totalAmmo =
       left.ammo +
       center.ammo +
       right.ammo;

        // clear slots
        readyFireSlots[leftIndex].ClearSlot();
        readyFireSlots[rightIndex].ClearSlot();

        // destroy side cannons
        left.MergeAndDestory(center);
        right.MergeAndDestory(center);

        await UniTask.DelayFrame(1);

        if(center == null)
        {
            isMerging = false;
            return;
        }

        center.ammo = totalAmmo;
        center.activeAmmo = 0;
        center.AmmoText.text = totalAmmo.ToString();

        Debug.Log("Merged cannons at " + centerIndex);

        await UniTask.WaitForSeconds(0.3f);

        if (center != null)
        {
            center.CanFireBool(true);
            center.CannonConbineEffect();
        }

        isMerging = false;
    }

    //Merging Cannon

    //Linking Cannon

    Cannon GetRandomAdjacent(Cannon cannon)
    {
        int x = cannon.gridX;
        int y = cannon.gridY;

        List<Cannon> candidates = new List<Cannon>();

        Vector2Int[] dirs = new Vector2Int[]
        {
        new Vector2Int(1,0),
        new Vector2Int(-1,0),
        new Vector2Int(0,1),
        new Vector2Int(0,-1)
        };

        foreach (var dir in dirs)
        {
            int nx = x + dir.x;
            int ny = y + dir.y;

            Cannon neighbor = GetCannonAt(nx, ny);

            if (neighbor != null && !neighbor.isLinked)
            {
                candidates.Add(neighbor);
            }
        }

        if (candidates.Count == 0)
            return null;

        return candidates[Random.Range(0, candidates.Count)];
    }

    public bool CanFitLinkedCannons()
    {
        var active = GetActiveSlotIndices();

        for (int i = 0; i < active.Count - 1; i++)
        {
            int a = active[i];
            int b = active[i + 1];
            
            //double check near index different = 1
            if (b != a + 1)
                continue;
            
            if (readyFireSlots[a].IsEmpty() && readyFireSlots[b].IsEmpty())
                return true;
        }

        return false;
    }

    public void MoveLinkedCannons(Cannon a, Cannon b)
    {
        var active = GetActiveSlotIndices();

        for (int i = 0; i < active.Count - 1; i++)
        {
            int slotA = active[i];
            int slotB = active[i + 1];

            if (readyFireSlots[slotA].IsEmpty() && readyFireSlots[slotB].IsEmpty())
            {
                PlaceCannon(a, slotA);
                PlaceCannon(b, slotB);

                return;
            }
        }
    }

    void PlaceCannon(Cannon cannon, int slotIndex)
    {
        cannon.gridX = -1;
        cannon.gridY = -1;

        cannon.CallWhatBoxes(false);

        readyFireSlots[slotIndex].SetCannon(cannon, slotIndex);
    }

    public Cannon GetCannonAt(int x, int y)
    {
        if (x < 0 || x >= width || y < 0 || y >= height)
            return null;

        return cannonGrid[x, y];
    }
    //Linking Cannon

    int FindAvailableSlot(int preferredColumn)
    {
        var active = GetActiveSlotIndices();

        if (active.Count == 0)
            return -1;

        int offset = GetStartOffset(active.Count);

        int preferredIndex = Mathf.Clamp(preferredColumn + offset, 0, active.Count - 1);

        //look for left slots then right slot, then look for other slot to fill in
        for (int i = 0; i < active.Count; i++)
        {
            int leftIndex = preferredIndex - i;
            int rightIndex = preferredIndex + i;

            // check left
            if (leftIndex >= 0)
            {
                int slot = active[leftIndex];
                if (readyFireSlots[slot].IsEmpty())
                    return slot;
            }

            // check right
            if (rightIndex < active.Count)
            {
                int slot = active[rightIndex]; 
                if (readyFireSlots[slot].IsEmpty())
                    return slot;
            }
        }

        return -1;
    }

    int GetStartOffset(int activeCount)
    {
        return (activeCount - width) / 2;
    }

    List<int> GetActiveSlotIndices()
    {
        List<int> indices = new List<int>();

        for (int i = 0; i < readyFireSlots.Length; i++)
        {
            if (i == 0 && !unlockLeftSlot)
                continue;

            if (i == readyFireSlots.Length - 1 && !unlockRightSlot)
                continue;

            indices.Add(i);
        }

        return indices;
    }

    public bool isReadySlotFull(int preferredColumn)
    {
        return FindAvailableSlot(preferredColumn) == -1;
    }

    public Vector3 GridToWorld(int x, int y)
    {
        return spawnOrigin.position + new Vector3(x * 3, -y * 2, 0);
    }

    public List<CannonFireSlot> GetActiveReadySlots()
    {
        List<CannonFireSlot> active = new List<CannonFireSlot>();

        for (int i = 0; i < readyFireSlots.Length; i++)
        {
            if (i == 0 && !unlockLeftSlot)
                continue;

            if (i == readyFireSlots.Length - 1 && !unlockRightSlot)
                continue;

            active.Add(readyFireSlots[i]);
        }

        return active;
    }

    void GenerateLinkedPairs(int pairCount)
    {
        List<Cannon> allCannons = new List<Cannon>();

        // collect all cannon
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (cannonGrid[x, y] != null)
                    allCannons.Add(cannonGrid[x, y]);
            }
        }

        int createdPairs = 0;
        int safety = 100; // prevent infinite loop

        while (createdPairs < pairCount && safety-- > 0)
        {
            Cannon a = allCannons[Random.Range(0, allCannons.Count)];

            if (a == null || a.isLinked)
                continue;

            Cannon b = GetRandomAdjacent(a);

            if (b == null || b.isLinked)
                continue;

            a.isLinked = true;
            b.isLinked = true;

            a.linkedCannon = b;
            b.linkedCannon = a;

            a.CreateLinkLine();
            b.linkLine = a.linkLine;

            createdPairs++;
        }

        Debug.Log($"Generated {createdPairs} linked pairs");
    }

    public void GenerateCannons(LevelData level)
    {
        if(cannonGrid == null)
            cannonGrid = new Cannon[width, height];

        List<BlockColor> ammoList = new List<BlockColor>();

        foreach (var cannon in level.cannons)
        {
            for (int i = 0; i < cannon.cannonCount; i++)
            {
                Cannon newCannon = Instantiate(cannonPrefab);
                newCannon.color = cannon.color;
                newCannon.ammo = cannon.ammoPerCannon;
                newCannon.UpdateAmmoUI();

                SpawnCannonFormData(newCannon);
            }
        }

        if (level.linkCannonMode)
        {
            GenerateLinkedPairs(level.setLinkCannonPairNum);
        }

    }

    void SpawnCannonFormData(Cannon cannon)
    {
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (cannonGrid[x, y] == null)
                {
                    cannonGrid[x, y] = cannon;

                    cannon.name = $"Cannon {cannon.color}, X: {x}, Y: {y}";

                    cannon.SetGridPosition(x, y);

                    return;
                }
            }
        }

        Debug.LogWarning("Cannon grid is full!");
    }

    public bool AreAllReadySlotsFull()
    {
        var active = GetActiveReadySlots();

        foreach (var slot in active)
        {
            if (slot.IsEmpty())
                return false;
        }

        return true;
    }

    //Check a player lose yet
    public bool HasAnyValidMove()
    {
        //check ready slot first
        foreach (var slot in readyFireSlots)
        {
            Cannon cannon = slot.activeCannon;

            if (cannon == null)
                continue;

            if (cannon.ammo <= 0)
                continue;

            if (CanShoot(cannon))
                return true;
        }

        // check ALL cannons in grid
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Cannon cannon = cannonGrid[x, y];

                if (cannon == null)
                    continue;

                if (cannon.ammo <= 0)
                    continue;

                if (cannon.isLinked)
                {
                    if (!CanFitLinkedCannons())
                        continue;

                    if (CanShoot(cannon))
                        return true;
                }
                else
                {
                    if (!HasEmptyReadySlot())
                        continue;

                    if (CanShoot(cannon))
                        return true;
                }
            }
        }

        return false;
    }

    bool HasEmptyReadySlot()
    {
        foreach (var slot in readyFireSlots)
        {
            if (slot == readyFireSlots[0] && !unlockLeftSlot)
                continue;

            if (slot == readyFireSlots[readyFireSlots.Length - 1] && !unlockRightSlot)
                continue;

            if (slot.IsEmpty())
                return true;
        }

        return false;
    }
    bool CanShoot(Cannon cannon)
    {
        if (cannon.ammo <= 0)
            return false;

        foreach (var item in GridManager.Instance.bottomBlocks)
        {
            if (item == null)
                continue;

            Block block = item as Block;

            if (block != null && block.color == cannon.color)
                return true;

        }

        return false;
    }

    public void ActiveLockedSlots()
    {
        readyFireSlots[0].gameObject.SetActive(true);
        readyFireSlots[4].gameObject.SetActive(true);
    }

    public bool HasCannonWithColor(BlockColor color)
    {
        // check grid cannons
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Cannon cannon = cannonGrid[x, y];

                if (cannon != null && cannon.color == color)
                    return true;
            }
        }

        // check ready slots
        foreach (var slot in readyFireSlots)
        {
            if (slot == readyFireSlots[0] && !unlockLeftSlot)
                continue;

            if (slot == readyFireSlots[readyFireSlots.Length - 1] && !unlockRightSlot)
                continue;

            if (slot.activeCannon != null && slot.activeCannon.color == color)
                return true;
        }

        return false;
    }
}
