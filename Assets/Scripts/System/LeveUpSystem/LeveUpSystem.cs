using System.Collections.Generic;
using QFramework;
using NotImplementedException = System.NotImplementedException;

namespace ProjectSurvival
{
    public class LeveUpSystem:AbstractSystem
    {
        public List<LeveUpItem> LeveUpItems { get; } = new();
        
        public static EasyEvent OnUpgradeStateChanged = new();
        public LeveUpItem AddItem(LeveUpItem item)
        {
            LeveUpItems.Add(item);
            return item;
        }
        protected override void OnInit()
        {
            AddItem(new LeveUpItem()
                .WithKey("simple_damage_Lv1")
                .WithDescription("提升伤害力Lv1")
                .WithPrice(5)
                .OnUpgrade((_) =>
                {
                    Global.AbilityDamage.Value *= 1.5f;
                })
            );
        }
    }
}