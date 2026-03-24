using UnityEngine;
using Cysharp.Threading.Tasks;

public class WiningAnimationEventHandler : MonoBehaviour
{

    
    public void CallCoinPopUIParticle()
    {
        WiningPanelUIHandler.instance.CallUICoinPopPs();
    }

    public void CallWiningSound()
    {
        SFXManager.Instance.PlaySFX("WiningSound");
    }

    public void CallCoinSound()
    {
        SFXManager.Instance.PlaySFX("CoinSoud");
    }

    public void CallCoinTotalDataApplyToUI()
    {
        WiningPanelUIHandler.instance.ApplyTotoalCoinDataToUI();
    }

    public void CallFillTotoalDataApplyToUI()
    {
        WiningPanelUIHandler.instance.ApplyTotalFillDatatoUI();
    }

    public async UniTask CallCoinSoundMuiltp()
    {
        SFXManager.Instance.PlaySFX("CoinSound");
        await UniTask.WaitForSeconds(0.1f);
        SFXManager.Instance.PlaySFX("CoinSound");
        await UniTask.WaitForSeconds(0.1f);
        SFXManager.Instance.PlaySFX("CoinSound");
        await UniTask.WaitForSeconds(0.1f);
        SFXManager.Instance.PlaySFX("CoinSound");
        await UniTask.WaitForSeconds(0.1f);
        SFXManager.Instance.PlaySFX("CoinSound");
    }

    public async UniTask CallCoinReceiveSoundMuiltp()
    {
        SFXManager.Instance.PlaySFX("CoinReceiveSound");
        await UniTask.WaitForSeconds(0.1f);
        SFXManager.Instance.PlaySFX("CoinReceiveSound");
        await UniTask.WaitForSeconds(0.1f);
        SFXManager.Instance.PlaySFX("CoinReceiveSound");
        await UniTask.WaitForSeconds(0.1f);
        SFXManager.Instance.PlaySFX("CoinReceiveSound");
        await UniTask.WaitForSeconds(0.1f);
        SFXManager.Instance.PlaySFX("CoinReceiveSound");
    }
}
