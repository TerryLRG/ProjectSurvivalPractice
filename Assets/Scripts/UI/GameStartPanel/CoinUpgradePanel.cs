/****************************************************************************
 * 2025.5 GRAVEROBBER-PC
 ****************************************************************************/

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using QFramework;
using Unity.VisualScripting;

namespace ProjectSurvival
{
    public partial class CoinUpgradePanel : UIElement, IController
    {
        private void Awake()
        {
            Global.Coin.RegisterWithInitValue((CoinCOunt) =>
            {
                coinCountText.text = $"金币：{CoinCOunt}";
            }).UnRegisterWhenGameObjectDestroyed(gameObject);

            btnClose.onClick.AddListener(() => { this.Hide(); });


            foreach (var coinUpgradeItem in this.GetSystem<CoinUpgradeSystem>().CoinUpgradeItems)
            {
                var item = btnUpgradeTemplate.InstantiateWithParent(this.CoinUpgradeItremRoot);
                var coinCache = coinUpgradeItem;
                item.transform.Find("btnText").GetComponent<Text>().text =
                    $"{coinCache.Description} {coinCache.Price}金币——动态生成";
                
                //添加玩家信息
                if (coinCache.Description =="金币掉落概率")
                {
                    Global.CoinPercent.RegisterWithInitValue((coinPercent) =>
                    {
                        Debug.Log("代码运行到给文本赋值了");
                        item.transform.Find("InfoText").GetComponent<Text>().text = $"{coinCache.Description}:{coinPercent}";
                    }).UnRegisterWhenGameObjectDestroyed(gameObject);
                }
                else if (coinCache.Description.Contains("经验掉落概率"))
                {
                    Global.ExpPercent.RegisterWithInitValue((expPercent) =>
                    {
                        item.transform.Find("InfoText").GetComponent<Text>().text = $"{coinCache.Description}:{expPercent}";
                    }).UnRegisterWhenGameObjectDestroyed(gameObject);
                }
                else if (coinCache.Description.Contains("玩家最大生命值"))
                {
                    Global.MaxHp.RegisterWithInitValue((maxHp) =>
                    {
                        item.transform.Find("InfoText").GetComponent<Text>().text = $"{coinCache.Description}:{maxHp}";
                    }).UnRegisterWhenGameObjectDestroyed(gameObject);
                }
                //判断当前金币是否够消费，如果不够则变为不可点击
                Global.Coin.RegisterWithInitValue((coinCount) =>
                {
                    if (coinCount>=coinCache.Price)
                    {
                        item.interactable  = true;
                    }
                    else
                    {
                        item.interactable  = false;
                    }
                }).UnRegisterWhenGameObjectDestroyed(gameObject);
                
                item.GetComponent<Button>().onClick.AddListener(() =>
                {
                    coinCache.Upgrade();
                    AudioKit.PlaySound("AbilityLevelUp");
                });
                item.Show();
            }
        }

        protected override void OnBeforeDestroy()
        {
        }

        public IArchitecture GetArchitecture()
        {
            return Global.Interface;
        }
    }
}