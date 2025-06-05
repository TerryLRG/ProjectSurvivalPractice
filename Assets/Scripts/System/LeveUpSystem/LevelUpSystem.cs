using System.Collections.Generic;
using System.Linq;
using QFramework;
using Unity.VisualScripting;
using NotImplementedException = System.NotImplementedException;

namespace ProjectSurvival
{
    public class LevelUpSystem : AbstractSystem
    {
        public List<LeveUpItem> LevelUpItems { get; } = new();

        public static EasyEvent OnUpgradeStateChanged = new();

        public void ResetData()
        {
            LevelUpItems.Clear();

            //普通剑升级系统
            AddItem(new LeveUpItem()
                .WithKey("simple_Sword")
                .WithDescription((lv) =>
                {
                    return lv switch
                    {
                        1 => $"剑Lv{lv}：攻击身边的敌人",
                        2 => $"剑Lv{lv}:\n攻击力+3数量+2",
                        3 => $"剑Lv{lv}:\n攻击力+2间隔-0.25s",
                        4 => $"剑Lv{lv}:\n攻击力+2间隔-0.25s",
                        5 => $"剑Lv{lv}：\n攻击力+3数量+2",
                        6 => $"剑Lv{lv}:\n范围+1间隔-0.25s",
                        7 => $"剑Lv{lv}:\n攻击力+3数量+2",
                        8 => $"剑Lv{lv}:\n攻击力+2范围+1",
                        9 => $"剑Lv{lv}:\n攻击力+3间隔-0.25",
                        10 => $"剑Lv{lv}:\n攻击力+3数量+2",
                        _ => null
                    };
                })
                .OnUpgrade((_, lv) =>
                {
                    switch (lv)
                    {
                        case 1:
                            //使用默认值
                            break;
                        case 2:
                            Global.AbilityDamage.Value += 3;
                            Global.SimpleSwordCount.Value += 2;
                            break;
                        case 3:
                            Global.AbilityDamage.Value += 2;
                            Global.AttackDuration.Value -= 0.25f;
                            break;
                        case 4:
                            Global.AbilityDamage.Value += 2;
                            Global.AttackDuration.Value -= 0.25f;
                            break;
                        case 5:
                            Global.AbilityDamage.Value += 3;
                            Global.SimpleSwordCount.Value += 2;
                            break;
                        case 6:
                            Global.SimpleSwordRange.Value += 1f;
                            Global.AttackDuration.Value -= 0.25f;
                            break;
                        case 7:
                            Global.AbilityDamage.Value += 3;
                            Global.SimpleSwordCount.Value += 2;
                            break;
                        case 8:
                            Global.SimpleSwordRange.Value += 1f;
                            Global.AbilityDamage.Value += 2;
                            break;
                        case 9:
                            Global.AbilityDamage.Value += 3;
                            Global.AttackDuration.Value -= 0.25f;
                            break;
                        case 10:
                            Global.AbilityDamage.Value += 3;
                            Global.SimpleSwordCount.Value += 2;
                            break;
                    }
                })
            );

            //飞刀升级系统
            AddItem(new LeveUpItem()
                .WithKey("simple_Sword")
                .WithDescription((lv) =>
                {
                    return lv switch
                    {
                        1 => $"飞刀Lv{lv}：\n向最近的敌人发射一把飞刀",
                        2 => $"飞刀Lv{lv}:\n攻击力+3 数量+2",
                        3 => $"飞刀Lv{lv}:\n攻击力+1 数量+1 间隔-0.1s",
                        4 => $"飞刀Lv{lv}:\n穿透+1 数量+1 间隔-0.1s",
                        5 => $"飞刀Lv{lv}：\n攻击力+3 数量+1",
                        6 => $"飞刀Lv{lv}:\n数量+1 间隔-0.1s",
                        7 => $"飞刀Lv{lv}:\n数量+1 穿透+1 间隔-0.1",
                        8 => $"飞刀Lv{lv}:\n攻击力+3 数量+1",
                        9 => $"飞刀Lv{lv}:\n数量+1 间隔-0.1",
                        10 => $"飞刀Lv{lv}:\n攻击力+3 数量+1",
                        _ => null
                    };
                })
                .OnUpgrade((_, lv) =>
                {
                    switch (lv)
                    {
                        case 1:
                            //使用默认值
                            break;
                        case 2:
                            Global.SimpleKnifeDamage.Value += 3;
                            Global.SimpleKnifeCount.Value += 2;
                            break;
                        case 3:
                            Global.SimpleKnifeDamage.Value += 1;
                            Global.SimpleKnifeCount.Value += 1;
                            Global.SimpleKnifeDuration.Value -= 0.1f;
                            break;
                        case 4:
                            Global.SimpleKnifeCount.Value += 1;
                            Global.SimpleKnifeDuration.Value -= 0.1f;
                            Global.SimpleKnifeAttackCount.Value++;
                            break;
                        case 5:
                            Global.SimpleKnifeDamage.Value += 3;
                            Global.SimpleKnifeCount.Value += 1;
                            break;
                        case 6:
                            Global.SimpleKnifeCount.Value += 1;
                            Global.SimpleKnifeDuration.Value -= 0.1f;
                            break;
                        case 7:
                            Global.SimpleKnifeCount.Value += 1;
                            Global.SimpleKnifeDuration.Value -= 0.1f;
                            Global.SimpleKnifeAttackCount.Value++;
                            break;
                        case 8:
                            Global.SimpleKnifeDamage.Value += 3;
                            Global.SimpleKnifeCount.Value += 1;
                            break;
                        case 9:
                            Global.SimpleKnifeCount.Value += 1;
                            Global.SimpleKnifeDuration.Value -= 0.1f;
                            break;
                        case 10:
                            Global.SimpleKnifeDamage.Value += 3;
                            Global.SimpleKnifeCount.Value += 1;
                            break;
                    }
                })
            );
        }

        public LeveUpItem AddItem(LeveUpItem item)
        {
            LevelUpItems.Add(item);
            return item;
        }

        protected override void OnInit()
        {
            ResetData();
            Global.Level.Register(level => Roll());
        }

        private void Roll()
        {
            foreach (var levelUpItem in LevelUpItems)
            {
                levelUpItem.Visible.Value = false;
            }

            var resultItem = LevelUpItems.Where((item) => !item.UpgradeFinish).ToList().GetRandomItem();
            if (resultItem != null)
            {
                resultItem.Visible.Value = true;
            }
        }
    }
}