/****************************************************************************
 * 2025.6 GRAVEROBBER-PC
 ****************************************************************************/

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace ProjectSurvival
{
    public partial class TreasurePanel : UIElement, IController
    {
        private void Start()
        {
            BtnConfirm.onClick.AddListener(() =>
            {
                Time.timeScale = 1f;
                this.Hide();
            });
        }

        private void OnEnable()
        {
            LevelUpSystem levelUpSystem = this.GetSystem<LevelUpSystem>();

            var matchedPairedItem = levelUpSystem.LevelUpItems.Where(item =>
            {
                if (item.currentLevel.Value >= 7)
                {
                    var containsInPair = levelUpSystem.Pairs.ContainsKey(item.Key);
                    var pairedItemKey = levelUpSystem.Pairs[item.Key];
                    var pairedItemStartUpgrade = levelUpSystem.Dictionary[pairedItemKey].currentLevel.Value > 0;
                    var pairedUnlocked = levelUpSystem.PairedProperties[item.Key].Value;
                    return containsInPair && pairedItemStartUpgrade && !pairedUnlocked;
                }

                return false;
            });
            //如果条件满足解锁超级武器则执行超级武器解锁逻辑，否则执行之前的宝箱逻辑；
            if (matchedPairedItem.Any())
            {
                var item = matchedPairedItem.ToList().GetRandomItem();
                Content.text = $"<b>合成后的{item.Name}</b>解锁！\n";
                while (!item.UpgradeFinish)
                {
                    item.Upgrade();
                }

                levelUpSystem.PairedProperties[item.Key].Value = true;
            }
            else
            {
                var leveUpItems = levelUpSystem.LevelUpItems
                    .Where(item => item.currentLevel.Value > 0 && !item.UpgradeFinish).ToList();
                if (leveUpItems.Count > 0)
                {
                    var item = leveUpItems.GetRandomItem();
                    Content.text = item.Description;
                    item.Upgrade();
                }
                else
                {
                    if (Global.Hp.Value < Global.MaxHp.Value)
                    {
                        Content.text = "恢复1血量";
                        AudioKit.PlaySound(QAssetBundle.Sfx.HP);
                        Global.Hp.Value++;
                        return;
                    }

                    Content.text = "增加50金币";
                    Global.Coin.Value += 50;
                }
            }
        }

        public IArchitecture GetArchitecture()
        {
            return Global.Interface;
        }
    }
}