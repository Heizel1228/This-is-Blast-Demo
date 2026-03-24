using UnityEngine;
using DG.Tweening;

public class Bullet : MonoBehaviour
{
    GridItem target;
    Cannon cannon;

    public float speed = 10f;

    public GameObject bulletTrail;

    public bool stopFire = false;

    Vector3 targetPosition;

    bool hasResolved = false;

    public void Init(GridItem _target, Cannon _cannon)
    {
        target = _target;
        cannon = _cannon;

        targetPosition = _target.transform.position;
    }

    void Update()
    {
        if (target == null)
        {
            ResolveBullet();
            return;
        }
       
        transform.position = Vector3.MoveTowards(transform.position,target.transform.position, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target.transform.position) < 0.1f)
        {
            HitTarget();
        }
        
    }

    void HitTarget()
    {
        if (hasResolved) return;
        hasResolved = true;

        SFXManager.Instance.PlaySFX("Bullet_Hit");

        GameObject vfxInstance = Instantiate(VFXManager.Instance.OutVfx("HitEffect"), targetPosition,Quaternion.identity);

        bulletTrail.transform.SetParent(null, true); 

        Destroy(bulletTrail, 1f);
        Destroy(vfxInstance, 1f);

        if (!stopFire && target != null)
        {
            // Cache the block x and y first 
            int blockx = target.x;
            int blocky = target.y;

            // Clear the block x and y in the grid
            if (GridManager.Instance != null)
            {
                if (blockx >= 0 && blockx < GridManager.Instance.width &&
                    blocky >= 0 && blocky < GridManager.Instance.height)
                {
                    if (GridManager.Instance.grid[blockx, blocky] == target)
                    {
                        GridManager.Instance.grid[blockx, blocky] = null;

                        target.x = -1;
                        target.y = -1;
                    }
                }
            }

            //Destroy(target.gameObject);
            GridItem item = target.GetComponent<GridItem>();

            if(item != null)
            {
                item.OnHit(cannon);
            }


            GridManager.Instance.ResolveBoard();
            GameManager.Instance.CheckLevelComplete();
            //GameManager.Instance.CheckLoseCondition();
        }
        else if (target != null)
        {
            Block block = target as Block;

            if (block != null)
                block.isTargeted = false;
        }


        Destroy(gameObject);
        ResolveBullet();
    }

    //double check if merging dont waste ammo, and avoid block get targeted 
    public void CancelWithoutPenalty()
    {
        if (hasResolved) return;
        hasResolved = true;

        if (cannon != null)
        {
            cannon.activeAmmo--;

            cannon.ammo++;
            cannon.UpdateAmmoUI();
        }

        if (target != null)
        {
            Block block = target as Block;

            if (block != null)
                block.isTargeted = false;
        }

        Destroy(gameObject);
    }

    //if merging dont waste ammo
    void ResolveBullet()
    {
        if (hasResolved) return;
        hasResolved = true;

        if (cannon != null)
        {
            cannon.activeAmmo--;
        }

        Destroy(gameObject);
    }
}
