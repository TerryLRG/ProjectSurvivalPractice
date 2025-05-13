using System.Collections;
using System.Collections.Generic;
using ProjectSurvival.System.Save;
using UnityEngine;
using QFramework;
using NotImplementedException = System.NotImplementedException;

namespace ProjectSurvival
{
    public class CoinUpgradeSystem : AbstractSystem,ICanSave
    {
        public List<CoinUpgradeItem> CoinUpgradeItems { get; } = new();
        
        public static EasyEvent OnUpgradeStateChanged = new();
        protected override void OnInit()
        {
            var coinPercentItemLv1 = new CoinUpgradeItem()
                .WithKey("coin_percent_LV1")
                .WithDescription($"金币掉落概率Lv1")
                .WithPrice(5)
                .OnUpgrade((item) =>
                {
                    Global.CoinPercent.Value *= 1.1f;
                    Global.Coin.Value -= item.Price;
                });
            var coinPercentItemLv2 = new CoinUpgradeItem()
                .WithKey("coin_percent_LV2")
                .WithDescription($"金币掉落概率Lv2")
                .WithPrice(7)
                .Condition((_) => coinPercentItemLv1.UpgradeFinish)
                .OnUpgrade((item) =>
                {
                    Global.CoinPercent.Value *= 1.1f;
                    Global.Coin.Value -= item.Price;
                });
            //注册单个属性的升级状态变更事件，即lv1升级完成后即刻检查lv2是否可以显示
            coinPercentItemLv1.OnItemUpgrandeChanged.Register(() => coinPercentItemLv2.OnItemUpgrandeChanged.Trigger());
            
            var coinPercentItemLv3 = new CoinUpgradeItem()
                .WithKey("coin_percent_LV3")
                .WithDescription($"金币掉落概率Lv3")
                .WithPrice(11)
                .Condition((_) => coinPercentItemLv2.UpgradeFinish)
                .OnUpgrade((item) =>
                {
                    Global.CoinPercent.Value *= 1.1f;
                    Global.Coin.Value -= item.Price;
                });
            coinPercentItemLv2.OnItemUpgrandeChanged.Register(() => coinPercentItemLv3.OnItemUpgrandeChanged.Trigger());

            
            var expPercentItem = new CoinUpgradeItem()
                .WithKey("exp_percent")
                .WithDescription($"经验掉落概率")
                .WithPrice(5)
                .OnUpgrade((item) =>
                {
                    Global.ExpPercent.Value *= 1.1f;
                    Global.Coin.Value -= item.Price;
                });
            var maxHpItem = new CoinUpgradeItem()
                .WithKey("max_Hp")
                .WithDescription($"玩家最大生命值")
                .WithPrice(30)
                .OnUpgrade((item) =>
                {
                    Global.MaxHp.Value += 1;
                    Global.Coin.Value -= item.Price;
                });
            
            CoinUpgradeItems.Add(coinPercentItemLv1);    
            CoinUpgradeItems.Add(coinPercentItemLv2);    
            CoinUpgradeItems.Add(coinPercentItemLv3);    
            CoinUpgradeItems.Add(expPercentItem);    
            CoinUpgradeItems.Add(maxHpItem);
            Load();
            OnUpgradeStateChanged.Register(() => Save());
        }

        public void Save()
        {
            var saveSystem = this.GetSystem<SaveSystem>();
            foreach (var coinUpgradeItem in CoinUpgradeItems)
            {
                saveSystem.SaveBool(coinUpgradeItem.Key,coinUpgradeItem.UpgradeFinish);
            }
        }

        public void Load()
        {
            var saveSystem = this.GetSystem<SaveSystem>();
            foreach (var coinUpgradeItem in CoinUpgradeItems)
            {
                coinUpgradeItem.UpgradeFinish = saveSystem.LoadBool(coinUpgradeItem.Key, false);
            }
        }
    }
}
