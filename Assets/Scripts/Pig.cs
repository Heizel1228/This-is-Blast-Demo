using UnityEngine;

public class Pig : GridItem
{
    //public int hp = 5;

    public int coinReward = 5;

    public Block block;

    public void Init(Block _block)
    {
        block = _block;
    }

    public void Hit(Cannon cannon)
    {
        Die();
    }

    void Die()
    {
        //GameManager.Instance.AddCoins(coinReward);
        Debug.Log("Add 5 Coin !!");
        SpawnCoinPopUp();

        block.DestroyBlock();
    }

    private void SpawnCoinPopUp()
    {
        Vector3 vect3 = new Vector3(transform.position.x, transform.position.y, transform.position.z -1f);

        GameObject pop = Instantiate(GameManager.Instance.pigPopCoinPrefab, vect3, Quaternion.identity);

        WiningPanelUIHandler.instance.AddCoinAndApplyImmediately(coinReward);
        SFXManager.Instance.PlaySFX("PigCoinPop");

        Destroy(pop, 2f);
    }
}