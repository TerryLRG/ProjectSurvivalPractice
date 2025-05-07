using UnityEngine;
using UnityEngine.UI;
using QFramework;
using UnityEngine.SceneManagement;

namespace ProjectSurvival
{
    public class GameStartPanelData : UIPanelData
    {
    }

    public partial class GameStartPanel : UIPanel,IController
    {
        protected override void OnInit(IUIData uiData = null)
        {
            mData = uiData as GameStartPanelData ?? new GameStartPanelData();
            // please add init code here

            Global.Coin.RegisterWithInitValue((CoinCOunt) =>
            {
                coinCountText.text = $"金币：{CoinCOunt}";
                //至少有5金币才会显示升级按钮
                if (CoinCOunt < 5)
                {
                    ShowHideWithCoinCount.Hide();
                }
                else
                {
                    ShowHideWithCoinCount.Show();
                }
            }).UnRegisterWhenGameObjectDestroyed(gameObject);
            Global.CoinPercent.RegisterWithInitValue((coinPercent) =>
            {
                coinPercentText.text = $"当前金币掉率：{(coinPercent * 100f).ToString("0.00")}%";
            }).UnRegisterWhenGameObjectDestroyed(gameObject);
            Global.ExpPercent.RegisterWithInitValue((expPercent) =>
            {
                expPercentText.text = $"当前经验掉率：{(expPercent * 100f).ToString("0.00")}%";
            }).UnRegisterWhenGameObjectDestroyed(gameObject);

            Global.MaxHp.RegisterWithInitValue(maxHp =>
            {
                currentMaxHpText.text = $"当前角色最大血量：{maxHp}";
            }).UnRegisterWhenGameObjectDestroyed(gameObject);
            
            //点金币升级后显示金币升级系统面板
            btnCoinUpgrade.onClick.AddListener((() => { CoinUpgradePanel.gameObject.SetActive(true); }));
            btnClose.onClick.AddListener(() => { CoinUpgradePanel.gameObject.SetActive(false); });
            //升级经验掉落率
            btnExpPercentUpgrade.onClick.AddListener(() =>
            {
                AudioKit.PlaySound("AbilityLevelUp");
                Global.ExpPercent.Value += 0.1f;
                Global.Coin.Value -= 5;
            });
            //升级金币掉落率
            btnCoinPercentUpgrade.onClick.AddListener(() =>
            {
                AudioKit.PlaySound("AbilityLevelUp");
                Global.CoinPercent.Value += 0.1f;
                Global.Coin.Value -= 5;
            });
            
            //升级角色最大血量
            btnMaxHpUpgrade.onClick.AddListener(() =>
            {
                AudioKit.PlaySound("AbilityLevelUp");
                Global.MaxHp.Value += 1;
                Global.Coin.Value -= 30;
            });
            //开始游戏
            btnGameStart.onClick.AddListener(() =>
            {
                CloseSelf();
                SceneManager.LoadScene("GameScene");
            });
            
        }

        protected override void OnOpen(IUIData uiData = null)
        {
        }

        protected override void OnShow()
        {
        }

        protected override void OnHide()
        {
        }

        protected override void OnClose()
        {
        }

        public IArchitecture GetArchitecture()
        {
            return Global.Interface;
        }
    }
}