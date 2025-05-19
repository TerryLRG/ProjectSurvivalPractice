/****************************************************************************
 * 2025.5 GRAVEROBBER-PC
 ****************************************************************************/

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace ProjectSurvival
{
    public partial class LevelUpPanel : UIElement, IController
    {
        private LevelUpSystem lvUpSystem;
        private void Awake()
        {
            lvUpSystem = this.GetSystem<LevelUpSystem>();
            foreach (var levelUpItem in lvUpSystem.LevelUpItems)
            {
                // var item = levelUpItem;
                // var instanceCatch = LevelUpTemplate.InstantiateWithParent(LevelUpRoot).Show();
                // instanceCatch.GetComponentInChildren<Text>().text = item.Description;
                // instanceCatch.onClick.AddListener(() =>
                // {
                //     item.Upgrade();
                //     Hide();
                //     Time.timeScale = 1f;
                //     instanceCatch.Hide();
                // });
                var item = levelUpItem;
               
                LevelUpTemplate.InstantiateWithParent(LevelUpRoot).Self(self =>
                {
                    self.onClick.AddListener(() =>
                    {
                        item.Upgrade();
                        AudioKit.PlaySound("AbilityLevelUp");
                        Time.timeScale = 1f;
                        Hide();
                    });
                    var selftCatch = self;
                    item.currentLevel.RegisterWithInitValue(lv =>
                    {
                        selftCatch.GetComponentInChildren<Text>().text = $"{item.Description}";
                    }).UnRegisterWhenGameObjectDestroyed(selftCatch);
                    selftCatch.Hide();
                    item.Visible.Register((b) =>
                    {
                        if (b)
                        {
                            selftCatch.Show();
                        }
                        else
                        {
                            selftCatch.Hide();
                        }
                    }).UnRegisterWhenGameObjectDestroyed(selftCatch);
                    item.currentLevel.RegisterWithInitValue(lv =>
                    {
                        selftCatch.GetComponentInChildren<Text>().text = $"{item.Description}";
                    }).UnRegisterWhenGameObjectDestroyed(selftCatch);

                });
            }

            
        }

        

        protected override void OnBeforeDestroy()
        {
        }

        public IArchitecture GetArchitecture()
        {
            return Global.Interface;
        }
    }
}