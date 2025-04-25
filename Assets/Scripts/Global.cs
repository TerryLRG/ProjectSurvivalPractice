using System.Collections;
using System.Collections.Generic;
using QFramework;
using UnityEngine;

namespace ProjectSurvival
{
    public class Global : MonoBehaviour
    {
        public static BindableProperty<int> Experience = new BindableProperty<int>();
        public static BindableProperty<int> Level = new BindableProperty<int>(1);
        public static BindableProperty<float> AbilityDamage = new BindableProperty<float>(1);
        public static BindableProperty<float> CurrentTime = new BindableProperty<float>(0);
        public static BindableProperty<float> AttackDuration = new BindableProperty<float>(1.5f);
        public static BindableProperty<int> Coin = new  BindableProperty<int>(0); 

        public static void ResetData()
        {
            Experience.Value = 0;
            Level.Value = 1;
            AbilityDamage.Value = 1;
            AttackDuration.Value = 1.5f;
            CurrentTime.Value = 0;
            
            PlayerPrefs.GetInt(nameof(Coin), 0);
            //EnemyGenerator.EnemyCount.Value = 0;
        }

        public static int LevelUpToNextExperience()
        {
            return 5 * Global.Level.Value;
        }

        public static void GeneratePowerUp(Transform parent)
        {
            var randomValue = Random.Range(0, 100f);
            if (randomValue <= 90)
            {
                GeneratePowerUpManager.Instance.Exp.Instantiate()
                    .Position(parent.position)
                    .Show();
            }
            else
            {
                GeneratePowerUpManager.Instance.Coin.Instantiate()
                    .Position(parent.position)
                    .Show();
            }
        }
    }
}