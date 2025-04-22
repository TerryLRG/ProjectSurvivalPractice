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
            // please add init code here
            Global.Experience.RegisterWithInitValue(i => { ExpText.text = "经验值：" + i.ToString(); })
                .UnRegisterWhenGameObjectDestroyed(gameObject);

            Global.Level.RegisterWithInitValue(i => { LevelText.text = "等级：" + i.ToString(); })
                .UnRegisterWhenGameObjectDestroyed(gameObject);

            //临时逻辑
            //攒够5点经验就升一级
            Global.Experience.Register(i =>
            {
                if (Global.Experience.Value >= 5)
                {
                    Global.Experience.Value -= 5;
                    Global.Level.Value++;
                }
            }).UnRegisterWhenGameObjectDestroyed(gameObject);
            //升级时暂停游戏并选择能力

            Global.Level.Register(i =>
            {
                btnUpLevel.Show();
                Time.timeScale = 0;
            }).UnRegisterWhenGameObjectDestroyed(gameObject);

            btnUpLevel.Hide();
            btnUpLevel.onClick.AddListener(() =>
            {
                btnUpLevel.Hide();
                Time.timeScale = 1;
                Global.AbilityDamage.Value *= 1.5f;
            });
            
            Global.CurrentTime.RegisterWithInitValue((t) =>
            {
                
                if (Time.frameCount%30==0)
                {
                    int currentSecondsInt = Mathf.FloorToInt(t);
                    int seconds = currentSecondsInt % 60;
                    float minutes = currentSecondsInt / 60;
                    timeText.text = $"时间：{minutes:00}:{seconds:00}";
                }
            }).UnRegisterWhenGameObjectDestroyed(gameObject);
            ActionKit.OnUpdate.Register(() =>
            {
                if (Global.CurrentTime.Value>=120)
                {
                    UIKit.OpenPanel<GamePassPanel>();
                }
                Global.CurrentTime.Value += Time.deltaTime;
                
            }).UnRegisterWhenGameObjectDestroyed(gameObject);
        }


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