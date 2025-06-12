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
            AddItem(new LeveUpItem(true)
                .WithKey("simple_Sword")
                .WithName("简单剑")
                .WithMaxLevel(10)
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
                            Global.SimpleSwordUnlocked.Value = true;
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
            AddItem(new LeveUpItem(true)
                .WithKey("simple_knife")
                .WithName("飞刀")
                .WithMaxLevel(10)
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
                            Global.SimpleKnifeUnlocked.Value = true;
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
            
            //守卫剑升级系统
            AddItem(new LeveUpItem(true)
                .WithKey("simple_Rotate_Sword")
                .WithName("守卫剑")
                .WithMaxLevel(10)
                .WithDescription((lv) =>
                {
                    return lv switch
                    {
                        1 => $"守卫剑Lv{lv}：\n环绕主角身边的剑",
                        2 => $"守卫剑Lv{lv}:\n数量+1 攻击力+1",
                        3 => $"守卫剑Lv{lv}:\n攻击力+2 速度+25%",
                        4 => $"守卫剑Lv{lv}:\n速度+50%",
                        5 => $"守卫剑Lv{lv}：\n数量+1 攻击力+1",
                        6 => $"守卫剑Lv{lv}:\n攻击力+2 速度+25%",
                        7 => $"守卫剑Lv{lv}:\n数量+1 攻击力+1",
                        8 => $"守卫剑Lv{lv}:\n攻击力+2 速度+25%",
                        9 => $"守卫剑Lv{lv}:\n数量+1 攻击力+1",
                        10 => $"守卫剑Lv{lv}:\n攻击力+2 速度+25%",
                        _ => null
                    };
                })
                .OnUpgrade((_, lv) =>
                {
                    switch (lv)
                    {
                        case 1:
                            Global.SimpleRotateSworUnlocked.Value = true;
                            break;
                        case 2:
                            Global.SimpleRotateSwordCount.Value += 1;
                            Global.SimpleRotateSwordDamage.Value += 1;
                            break;
                        case 3:
                            Global.SimpleRotateSwordDamage.Value += 2;
                            Global.SimpleRotateSwordSpeed.Value *= 1.25f;
                            break;
                        case 4:
                            Global.SimpleRotateSwordSpeed.Value *= 1.5f;
                            break;
                        case 5:
                            Global.SimpleRotateSwordCount.Value += 1;
                            Global.SimpleRotateSwordDamage.Value += 1;
                            break;
                        case 6:
                            Global.SimpleRotateSwordDamage.Value += 2;
                            Global.SimpleRotateSwordSpeed.Value *= 1.25f;
                            break;
                        case 7:
                            Global.SimpleRotateSwordCount.Value += 1;
                            Global.SimpleRotateSwordDamage.Value += 1;
                            break;
                        case 8:
                            Global.SimpleRotateSwordDamage.Value += 2;
                            Global.SimpleRotateSwordSpeed.Value *= 1.25f;
                            break;
                        case 9:
                            Global.SimpleRotateSwordCount.Value += 1;
                            Global.SimpleRotateSwordDamage.Value += 1;
                            break;
                        case 10:
                            Global.SimpleRotateSwordDamage.Value += 2;
                            Global.SimpleRotateSwordSpeed.Value *= 1.25f;
                            break;
                    }
                })
            );
            
            //篮球升级系统
            AddItem(new LeveUpItem(true)
                .WithKey("simple_BasketBall")
                .WithName("篮球")
                .WithMaxLevel(10)
                .WithDescription((lv) =>
                {
                    return lv switch
                    {
                        1 => $"篮球Lv{lv}：\n在屏幕内反弹的篮球",
                        2 => $"篮球Lv{lv}:\n攻击力+3",
                        3 => $"篮球Lv{lv}:\n数量+1",
                        4 => $"篮球Lv{lv}:\n攻击力+3",
                        5 => $"篮球Lv{lv}：\n数量+1",
                        6 => $"篮球Lv{lv}:\n攻击力+3",
                        7 => $"篮球Lv{lv}:\n速度+20%",
                        8 => $"篮球Lv{lv}:\n攻击力+3",
                        9 => $"篮球Lv{lv}:\n速度+20%",
                        10 => $"篮球Lv{lv}:\n数量+1",
                        _ => null
                    };
                })
                .OnUpgrade((_, lv) =>
                {
                    switch (lv)
                    {
                        case 1:
                            Global.SimpleBasketBallUnlocked.Value = true;
                            break;
                        case 2:
                            Global.SimpleBasketBallDamage.Value += 3;
                            break;
                        case 3:
                            Global.SimpleBasketBallCount.Value += 1;
                            break;
                        case 4:
                            Global.SimpleBasketBallDamage.Value += 3;
                            break;
                        case 5:
                            Global.SimpleBasketBallCount.Value += 1;
                            break;
                        case 6:
                            Global.SimpleBasketBallDamage.Value += 3;
                            break;
                        case 7:
                            Global.SimpleBasketBallSpeed.Value *= 1.2f;
                            break;
                        case 8:
                            Global.SimpleBasketBallDamage.Value += 3;
                            break;
                        case 9:
                            Global.SimpleBasketBallSpeed.Value *= 1.2f;
                            break;
                        case 10:
                            Global.SimpleBasketBallCount.Value += 1;
                            break;
                    }
                })
            );
            
            //炸弹升级系统
            AddItem(new LeveUpItem(false)
                .WithKey("simple_BasketBall")
                .WithName("炸弹")
                .WithMaxLevel(10)
                .WithDescription((lv) =>
                {
                    return lv switch
                    {
                        1 => $"炸弹Lv{lv}：\n在屏幕内反弹的篮球",
                        2 => $"炸弹Lv{lv}:\n攻击力+3",
                        3 => $"炸弹Lv{lv}:\n数量+1",
                        4 => $"炸弹Lv{lv}:\n攻击力+3",
                        5 => $"炸弹Lv{lv}：\n数量+1",
                        6 => $"炸弹Lv{lv}:\n攻击力+3",
                        7 => $"炸弹Lv{lv}:\n速度+20%",
                        8 => $"炸弹Lv{lv}:\n攻击力+3",
                        9 => $"炸弹Lv{lv}:\n速度+20%",
                        10 => $"炸弹Lv{lv}:\n数量+1",
                        _ => null
                    };
                })
                .OnUpgrade((_, lv) =>
                {
                    switch (lv)
                    {
                        case 1:
                            Global.SimpleBombUnlocked.Value = true;
                            break;
                        case 2:
                            Global.SimpleBombDamage.Value += 5;
                            Global.SImpleBombPercent.Value += 0.05f;
                            break;
                        case 3:
                            Global.SimpleBombDamage.Value += 5;
                            Global.SImpleBombPercent.Value += 0.05f;
                            break;
                        case 4:
                            Global.SimpleBombDamage.Value += 5;
                            Global.SImpleBombPercent.Value += 0.05f;
                            break;
                        case 5:
                            Global.SimpleBombDamage.Value += 5;
                            Global.SImpleBombPercent.Value += 0.05f;
                            break;
                        case 6:
                            Global.SimpleBombDamage.Value += 5;
                            Global.SImpleBombPercent.Value += 0.05f;
                            break;
                        case 7:
                            Global.SimpleBombDamage.Value += 5;
                            Global.SImpleBombPercent.Value += 0.05f;
                            break;
                        case 8:
                            Global.SimpleBombDamage.Value += 5;
                            Global.SImpleBombPercent.Value += 0.05f;
                            break;
                        case 9:
                            Global.SimpleBombDamage.Value += 5;
                            Global.SImpleBombPercent.Value += 0.05f;
                            break;
                        case 10:
                            Global.SimpleBombDamage.Value += 5;
                            Global.SImpleBombPercent.Value += 0.05f;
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

            foreach (var leveUpItem in LevelUpItems.Where((item) => !item.UpgradeFinish).Take(5))
            {
                if (leveUpItem != null)
                {
                    leveUpItem.Visible.Value = true;
                }
            }
        }
    }
}