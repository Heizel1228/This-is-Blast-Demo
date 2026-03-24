using UnityEngine;

public class GridItem : MonoBehaviour
{
    public int x;
    public int y;

    public virtual void OnHit(Cannon canon)
    {
        //GameManager.Instance.CheckLoseCondition();
    }
}
