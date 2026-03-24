using DG.Tweening;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Cannon : MonoBehaviour
{
    [Header("Ammo State")]
    public int ammo = 5;
    public float fireRate = 1f;
    public GameObject projectilePrefab;
    public bool canShot = false;

    List<Bullet> bulletList = new List<Bullet>();

    public int activeAmmo;

    [Header("Link Cannon System")]
    public Cannon linkedCannon;
    public bool isLinked = false;
    [Header("Link Visual")]
    public LineRenderer linkLine;

    [Space (2)]

    [Header("Color State")]
    public BlockColor color;

    private float timer;

    [Header("Text State")]
    public TMP_Text AmmoText;

    [Header("Grid State")]
    public int gridX;
    public int gridY;

    [Header("What Boxes State")]
    public Image whatBoxImg;

    [Header("Target Object")]
    public GameObject _targetObj;

    private void Awake()
    {
        UpdateAmmoUI();
    }

    void Start()
    {
        Renderer renderer = GetComponentInChildren<Renderer>();

        if (color == BlockColor.Red)
            renderer.material.color = Color.red;
        if(color == BlockColor.Blue)
            renderer.material.color = Color.blue;
        if (color == BlockColor.Green)
            renderer.material.color = Color.green;
        if (color == BlockColor.Yellow)
            renderer.material.color = Color.yellow;
    }

    private void Update()
    {
        if (canShot)
        {
            timer += Time.deltaTime;

            if (timer >= fireRate)
            {
                timer = 0;
                TryShoot();
            }
        }

        if(isLinked && linkedCannon != null)
        {
            if(ammo <=0 && linkedCannon.ammo <= 0)
            {
                LeaveTogether();
            }
        }

        UpdateLinkLine();
    }


    void TryShoot()
    {
        if (ammo <= 0)
        {
            if (!isLinked && linkedCannon == null)
            {
                DestroyCannon();
                return;
            }
            return;
        }

        List<GridItem> targets = GetClosestTargets(color, 3);

        if (GameManager.Instance.debugMode)
            Debug.Log($"Target : {targets.Count}");

        GridItem target = GetNextTarget(targets);

        if (target == null)
        {
            //Debug.Log($"Cannon : {gameObject.name}, target is null !");
            return;
        }

        Shoot(target);
    }
    void Shoot(GridItem target)
    {
        if (canShot)
        {
            if (ammo <= 0)
                return;

            _targetObj = target.gameObject;

            Block block = target as Block; 

            if (block != null)
                block.isTargeted = true; 

            ammo--;
            activeAmmo++; 

            UseAmmo();

            GameObject bullet = Instantiate(projectilePrefab, transform.position, Quaternion.identity);

            Bullet proj = bullet.GetComponent<Bullet>();
            bulletList.Add(proj);
            proj.Init(target, this);
        }
    }


    public void UseAmmo()
    {
        UpdateAmmoUI();
        if (ammo <= 0)
        {
            if (!isLinked && linkedCannon == null)
                DestroyCannon();
        }
    }

    /// <summary>
    /// looking for closest target then look for target left to right
    /// </summary>
    /// <param name="color"></param>
    /// <param name="maxTargets"></param>
    /// <returns></returns>
    List<GridItem> GetClosestTargets(BlockColor color, int maxTargets = 3)
    {
        List<GridItem> candidates = new List<GridItem>();

        foreach (var item in GridManager.Instance.bottomBlocks)
        {
            if (item == null)
                continue;

            Block block = item as Block;
            if (block != null)
            {
                if (block.color != color)
                    continue;

                if (block.isTargeted)
                    continue;

                candidates.Add(block);
                continue;
            }
            /*
            Pig pig = item as Pig;
            if (pig != null)
            {
                candidates.Add(pig);
            }
            */
        }

        // sort: closest row first, then left ¡÷ right
        candidates.Sort((a, b) =>
        {
            int yCompare = a.y.CompareTo(b.y);
            if (yCompare == 0)
                return a.x.CompareTo(b.x);

            return yCompare;
        });

        if (candidates.Count > maxTargets)
            candidates = candidates.GetRange(0, maxTargets);

        return candidates;
    }

    int shootIndex = 0;
    /// <summary>
    /// looking for target and rotate between them
    /// </summary>
    GridItem GetNextTarget(List<GridItem> targets)
    {
        if (targets.Count == 0)
            return null;

        GridItem target = targets[shootIndex % targets.Count];

        shootIndex++;

        return target;
    }

    //Destroy linked and this obj
    void LeaveTogether()
    {
        canShot = false;

        if (linkedCannon != null)
        {
            linkedCannon.canShot = false;
            linkedCannon.isLinked = false;
        }

        isLinked = false;

        Cannon other = linkedCannon;

        linkedCannon = null;

        DestroyCannon();

        if (other != null)
            other.DestroyCannon();

        DestroyLinkLine();

        if (linkedCannon != null)
            linkedCannon.linkLine = null;
    }

    public void DestroyLinkLine()
    {
        if (linkLine != null)
        {
            Destroy(linkLine.gameObject);
            linkLine = null;
        }
    }

    public void CreateLinkLine()
    {
        if (linkLine != null)
            return;

        GameObject lineObj = new GameObject("LinkLine");
        linkLine = lineObj.AddComponent<LineRenderer>();

        linkLine.positionCount = 2;
        linkLine.startWidth = 0.1f;
        linkLine.endWidth = 0.1f;

        linkLine.material = new Material(Shader.Find("Sprites/Default"));
        linkLine.startColor = Color.white;
        linkLine.endColor = Color.white;

        linkLine.useWorldSpace = true;
    }

    void UpdateLinkLine()
    {
        if (!isLinked || linkedCannon == null)
        {
            if (linkLine != null)
                linkLine.enabled = false;

            return;
        }

        if (linkLine == null)
            CreateLinkLine();

        linkLine.enabled = true;

        linkLine.SetPosition(0, transform.position);
        linkLine.SetPosition(1, linkedCannon.transform.position);
    }

    //Set Cannon pos
    public void SetGridPosition(int x, int y)
    {
        gridX = x;
        gridY = y;

        transform.DOKill();

        Vector3 pos = CannonGridManager.Instance.GridToWorld(x, y);

        ChangeCannonColor();

        transform.DOMove(pos, 0.25f);
        if (GameManager.Instance.debugMode)
        {
            Debug.Log("SetGridPosition moving to " + pos);
            Debug.Log("SetGridPosition called for " + gameObject.name + " -> " + x + "," + y);
        }
    }

    private void ChangeCannonColor()
    {
        if (gridY >= 1)
        {
            AmmoText.color = new Color(1, 1, 1, 0.5f);

            int randomNumber = Random.Range(1, 3);
            if(randomNumber == 1 || GameManager.Instance.currentLevelIndex == 6)
            {
                if (GameManager.Instance.cannonHideInBox)
                    CallWhatBoxes(true);
            }
        }
        else 
        {
            AmmoText.color = new Color(1, 1, 1, 1f);

            if (GameManager.Instance.cannonHideInBox)
                CallWhatBoxes(false);
        }

    }

    //When merge destroy other cannon
    public void MergeAndDestory(Cannon cannon)
    {
        transform.DOMove(cannon.transform.position, 0.2f).OnComplete(() => {
            Destroy(gameObject);
        }); ;
    }

    public void CanFireBool(bool value)
    {
        canShot = value;

        if (!value)
        {
            StopFlyingBulletDamage();
        }
    }

    //Call when merging 
    public void StopAllActions()
    {
        canShot = false;
        timer = 0f;

        foreach (var bullet in bulletList)
        {
            if (bullet != null)
            {
                bullet.CancelWithoutPenalty();
            }
        }

        bulletList.Clear();
        activeAmmo = 0; 
    }

    public void StopFlyingBulletDamage()
    {
        foreach (var bullet in bulletList)
        {
            if (bullet != null)
            {
                bullet.stopFire = true;
            }
        }
    }

    public void CannonConbineEffect()
    {

        Vector3 newVector3 = new Vector3(transform.position.x, transform.position.y, transform.position.z - 1f);

        GameObject vfxInstance = Instantiate(VFXManager.Instance.OutVfx("CannonCombine"), newVector3, Quaternion.identity);

        SFXManager.Instance.PlaySFX("Cannon_Combe");

        transform.DOScale(1.75f, 0.3f);

        Destroy(vfxInstance, 1f);
    }

    //Call when merging //

    public void CallWhatBoxes(bool value)
    {
        whatBoxImg.gameObject.SetActive(value);
    }

    void DestroyCannon()
    {
        transform.DOScale(Vector3.zero, 0.4f).OnComplete(() => Destroy(gameObject));
    }

    public void UpdateAmmoUI()
    {
        AmmoText.text = ammo.ToString();
    }

}
