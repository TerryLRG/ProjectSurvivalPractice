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

            //点金币升级后显示金币升级系统面板
            btnCoinUpgrade.onClick.AddListener((() => { CoinUpgradePanel.gameObject.SetActive(true); }));
           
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