using System.Collections.Generic;
using System.Linq;
using QFramework;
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
            //攻击力升级
            var damageLv1 = AddItem(new LeveUpItem()
                .WithKey($"simple_damage")
                .WithDescription(lv => { return $"提升攻击力Lv{lv}";})
                .WithMaxLevel(10)
                .OnUpgrade((_, currentLevel) =>
                {
                    Global.AbilityDamage.Value +=1f;
                })
            );
          
            //攻击频率升级
            var durationLv1 = AddItem(new LeveUpItem()
                .WithKey("simple_duration")
                .WithDescription(lv=>$"提升攻击频率Lv{lv}")
                .WithMaxLevel(10)
                .OnUpgrade((_, currentLevel) =>
                {
                    Global.AttackDuration.Value *= 0.5f;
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
        private void Roll ()
        {
            foreach (var levelUpItem in LevelUpItems)
            {
                levelUpItem.Visible.Value = false;
            }
            var resultItem = LevelUpItems.Where((item) => !item.UpgradeFinish).ToList().GetRandomItem();
            if (resultItem!=null)
            {
                resultItem.Visible.Value = true;
            }
        }
    }
}