using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using QFramework;

namespace ProjectSurvival
{
    public class CoinUpgradeSystem : AbstractSystem
    {
        public List<CoinUpgradeItem> CoinUpgradeItems { get; } = new List<CoinUpgradeItem>();

        protected override void OnInit()
        {
            var coinPercentItem = new CoinUpgradeItem()
                .WithKey("coin_percent")
                .WithDescription($"金币掉落概率")
                .WithPrice(5)
                .OnUpgrade((item) =>
                {
                    Global.CoinPercent.Value *= 1.1f;
                    Global.Coin.Value -= item.Price;
                });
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
            
            CoinUpgradeItems.Add(coinPercentItem);    
            CoinUpgradeItems.Add(expPercentItem);    
            CoinUpgradeItems.Add(maxHpItem);    
        }
    }
}
