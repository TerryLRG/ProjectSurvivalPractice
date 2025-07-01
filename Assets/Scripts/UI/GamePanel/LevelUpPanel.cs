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
                    item.Visible.Register((visible) =>
                    {
                        if (visible)
                        {
                            selftCatch.Show();
                            if (lvUpSystem.Pairs.TryGetValue(item.Key,out var pairedName))
                            {
                                var pairedItem = lvUpSystem.Dictionary[pairedName];
                                if (pairedItem.currentLevel.Value>0&&item.currentLevel.Value==0)
                                {
                                    var pairedNameText = selftCatch.transform.Find("PairedNameText").GetComponent<Text>();
                                    pairedNameText.text = "配对技能：" + pairedItem.Name;
                                    pairedNameText.Show();
                                }
                                else
                                {
                                    selftCatch.transform.Find("PairedNameText").GetComponent<Text>().Hide();
                                }
                            }
                            else
                            {
                                selftCatch.transform.Find("PairedNameText").GetComponent<Text>().Hide();
                            }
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