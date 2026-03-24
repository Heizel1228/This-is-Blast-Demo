using System.Collections;
using UnityEngine;

public class CannonFireSlot : MonoBehaviour
{
    public Transform firePoint;

    public Cannon activeCannon;

    public bool HasCannon()
    {
        return activeCannon != null;
    }

    //send Cannon to ready fire slot
    public void SetCannon(Cannon cannon, int index)
    {
        activeCannon = cannon;

        cannon.transform.position = firePoint.position;

        CannonGridManager.Instance.CheckMergeAround(index);

        ChangeCannonColor(cannon);

        cannon.CanFireBool(false);

        StartCoroutine(EnableFireNextFrame(cannon));
    }


    //check if not merging then can start shooting
    IEnumerator EnableFireNextFrame(Cannon cannon)
    {
        yield return null; 

        if (!CannonGridManager.Instance.IsMerging())
        {
            cannon.CanFireBool(true);
        }
    }

    public bool IsEmpty()
    {
        return activeCannon == null;
    }

    public void ClearSlot()
    {
        activeCannon = null;
    }

    //use for gray ammo text when it's not at first row
    private void ChangeCannonColor(Cannon cannon)
    {
        if(cannon.gridY >= 1)
            cannon.AmmoText.color = new Color(1, 1, 1, 0.5f);
        else
            cannon.AmmoText.color = new Color(1, 1, 1, 1f);
    }
}
