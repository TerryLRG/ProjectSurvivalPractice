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

        public static void ResetData()
        {
            Experience.Value = 0;
            Level.Value = 1;
            AbilityDamage.Value = 1;
            CurrentTime.Value = 0;
        }
    }
}