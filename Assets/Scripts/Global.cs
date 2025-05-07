using System.Collections;
using System.Collections.Generic;
using QFramework;
using UnityEngine;

namespace ProjectSurvival
{
    public class Global:Architecture<Global>
    {
        public static BindableProperty<int> Experience = new BindableProperty<int>();
        public static BindableProperty<int> Level = new BindableProperty<int>(1);
        public static BindableProperty<float> AbilityDamage = new BindableProperty<float>(1);
        public static BindableProperty<float> CurrentTime = new BindableProperty<float>(0);
        public static BindableProperty<float> AttackDuration = new BindableProperty<float>(1.5f);
        public static BindableProperty<int> Coin = new BindableProperty<int>(0);
        public static BindableProperty<float> ExpPercent = new BindableProperty<float>(0.4f);
        public static BindableProperty<float> CoinPercent = new BindableProperty<float>(0.1f);
        public static BindableProperty<int> MaxHp = new BindableProperty<int>(3);
        public static BindableProperty<int> Hp = new BindableProperty<int>(3);

        public static void ResetData()
        {
            Hp.Value = MaxHp.Value;
            Experience.Value = 0;
            Level.Value = 1;
            AbilityDamage.Value = 1;
            AttackDuration.Value = 1.5f;
            CurrentTime.Value = 0;

            PlayerPrefs.GetInt(nameof(Coin), 0);
            //EnemyGenerator.EnemyCount.Value = 0;
        }

        [RuntimeInitializeOnLoadMethod]
        public static void AutoInitialize()
        {
            ResKit.Init();
            UIKit.Root.SetResolution(1920,1080,1);
            //先读取数据
            Coin.Value = PlayerPrefs.GetInt(nameof(Coin), 0);
            ExpPercent.Value = PlayerPrefs.GetFloat(nameof(ExpPercent), 0.4f);
            CoinPercent.Value = PlayerPrefs.GetFloat(nameof(CoinPercent), 0.1f);
            MaxHp.Value = PlayerPrefs.GetInt(nameof(MaxHp), 3);
            Hp.Value = MaxHp.Value;

            //注册变更事件，数据有变化后永久储存
            Coin.Register((coinCount) => { PlayerPrefs.SetInt(nameof(Coin), coinCount); });
            ExpPercent.Register((expPercent) => { PlayerPrefs.SetFloat(nameof(ExpPercent), expPercent); });
            CoinPercent.Register((coinPercent) => { PlayerPrefs.SetFloat(nameof(CoinPercent), coinPercent); });
            MaxHp.Register((maxHp) => { PlayerPrefs.SetInt(nameof(MaxHp), maxHp); });
        }

        public static int LevelUpToNextExperience()
        {
            return 5 * Global.Level.Value;
        }

        public static void GeneratePowerUp(Transform parent)
        {
            //测试用
            if (parent.gameObject.tag == "Player")
            {
                GeneratePowerUpManager.Instance.Bomb.Instantiate()
                    .Position(parent.position)
                    .Show();
                return;
            }
            //生成经验球
            var randomValue = Random.Range(0, 1f);
            if (randomValue <= ExpPercent.Value)
            {
                GeneratePowerUpManager.Instance.Exp.Instantiate()
                    .Position(parent.position)
                    .Show();
                return;
            }
            //生成金币
            randomValue = Random.Range(0, 1f);
            if (randomValue <= CoinPercent.Value)
            {
                GeneratePowerUpManager.Instance.Coin.Instantiate()
                    .Position(parent.position)
                    .Show();
                return;
            }
            //生成hp
            randomValue = Random.Range(0, 1f);
            if (randomValue<=0.1f)
            {
                GeneratePowerUpManager.Instance.MyHp.Instantiate()
                    .Position(parent.position)
                    .Show();
                return;
            }
            //生成炸弹
            randomValue = Random.Range(0, 1f);
            if (randomValue<=0.1f)
            {
                GeneratePowerUpManager.Instance.Bomb.Instantiate()
                    .Position(parent.position)
                    .Show();
                return;
            }
            //生成拾取经验道具
            randomValue = Random.Range(0, 1f);
            if (randomValue<=0.1f)
            {
                GeneratePowerUpManager.Instance.PickAllExp.Instantiate()
                    .Position(parent.position)
                    .Show();
                return;
            }

            
        }

        protected override void Init()
        {
            this.RegisterSystem(new CoinUpgradeSystem());
        }
    }
}