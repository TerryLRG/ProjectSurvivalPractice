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

        public IArchitecture GetArchitecture()
        {
            return Global.Interface;
        }
    }
}