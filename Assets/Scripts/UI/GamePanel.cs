using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace ProjectSurvival
{
    public class GamePanelData : UIPanelData
    {
    }

    public partial class GamePanel : UIPanel
    {
        
        protected override void OnInit(IUIData uiData = null)
        {
            mData = uiData as GamePanelData ?? new GamePanelData();
         
            Time.timeScale = 1f;
            
            btnUpgradeDamage.Hide();
            btnUpgradeDuration.Hide();
            //加载金币值
            
            
            //注册经验值变更事件
            Global.Experience.RegisterWithInitValue(i =>
                {
                    ExpText.text = $"经验值：（{Global.Experience.Value}/{Global.LevelUpToNextExperience()}）";
                })
                .UnRegisterWhenGameObjectDestroyed(gameObject);
            //注册等级变更事件
            Global.Level.RegisterWithInitValue(i =>
                {
                    ExpText.text = $"经验值：（{Global.Experience.Value}/{Global.LevelUpToNextExperience()}）";
                    LevelText.text = "等级：" + i.ToString();
                })
                .UnRegisterWhenGameObjectDestroyed(gameObject);

            
            Global.Experience.Register(i =>
            {
                if (Global.Experience.Value >= Global.LevelUpToNextExperience())
                {
                    AudioKit.PlaySound("LevelUp");
                    Global.Experience.Value -= Global.LevelUpToNextExperience();
                    Global.Level.Value++;
                }
            }).UnRegisterWhenGameObjectDestroyed(gameObject);
            
            //升级时暂停游戏并选择能力
            Global.Level.Register(i =>
            {
                btnUpgradeDamage.Show();
                btnUpgradeDuration.Show();
                Time.timeScale = 0;
            }).UnRegisterWhenGameObjectDestroyed(gameObject);

            btnUpgradeDamage.onClick.AddListener(() =>
            {
                AudioKit.PlaySound("AbilityLevelUp");
                btnUpgradeDamage.Hide();
                btnUpgradeDuration.Hide();
                Time.timeScale = 1;
                Global.AbilityDamage.Value *= 1.5f;
            });
            
            btnUpgradeDuration.onClick.AddListener(() =>
            {
                AudioKit.PlaySound("AbilityLevelUp");
                btnUpgradeDamage.Hide();
                btnUpgradeDuration.Hide();
                Time.timeScale = 1;
                Global.AttackDuration.Value *= 0.5f;
            });

            Global.CurrentTime.RegisterWithInitValue((t) =>
            {
                if (Time.frameCount % 30 == 0)
                {
                    int currentSecondsInt = Mathf.FloorToInt(t);
                    int seconds = currentSecondsInt % 60;
                    int minutes = currentSecondsInt / 60;
                    timeText.text = $"时间：{minutes:00}:{seconds:00}";
                }
            }).UnRegisterWhenGameObjectDestroyed(gameObject);

            EnemyGenerator enemyGenerator = FindObjectOfType<EnemyGenerator>();

            //判断是否通关游戏
            ActionKit.OnUpdate.Register(() =>
            {
                if (enemyGenerator.IsLastWave && EnemyGenerator.EnemyCount.Value == 0 &&
                    enemyGenerator.CurrentWave == null && Global.CurrentTime.Value > 30)
                {
                    UIKit.OpenPanel<GamePassPanel>();
                }

                Global.CurrentTime.Value += Time.deltaTime;
            }).UnRegisterWhenGameObjectDestroyed(gameObject);

            EnemyGenerator.EnemyCount.RegisterWithInitValue((enemyCount) =>
            {
                enemyCountText.text = $"剩余敌人：{enemyCount.ToString()}";
            }).UnRegisterWhenGameObjectDestroyed(gameObject);
            Global.Coin.RegisterWithInitValue((coinCount) =>
            { 
                CoinCountText.text = $"金币数量：{coinCount.ToString()}";
            }).UnRegisterWhenGameObjectDestroyed(gameObject);
            
            Global.Hp.RegisterWithInitValue(hp =>
            {
                HPText.text = $"HP:{hp}/{Global.MaxHp.Value}";
            }).UnRegisterWhenGameObjectDestroyed(gameObject);
            Global.MaxHp.RegisterWithInitValue(maxHp =>
            {
                HPText.text = $"HP:{Global.Hp.Value}/{maxHp}";
            }).UnRegisterWhenGameObjectDestroyed(gameObject);
        }

        // private void OnGUI()
        // {
        //     GUILayout.Label($"coinPercent{Global.CoinPercent.Value.ToString("0.00")}");
        //     GUILayout.Label($"expPercent{Global.ExpPercent.Value.ToString("0.00")}");
        // }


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
    }
}