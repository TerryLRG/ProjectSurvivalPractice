using System;
using UnityEngine;
using QFramework;
using UnityEngine.Serialization;
using Object = System.Object;

namespace ProjectSurvival
{
    public partial class SimpleAbility : ViewController
    {
        [SerializeField] private float distanceFromPlayer = 5;

        [FormerlySerializedAs("currentScenes")] [SerializeField]
        private float currentSecond = 1.5f;
        void Start()
        {
            
        }

        private void Update()
        {
            currentSecond += Time.deltaTime;
            if (currentSecond > Global.AttackDuration.Value)
            {
                currentSecond = 0f;
                var enemies = FindObjectsByType<Enemy>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
                foreach (var enemy in enemies)
                {
                    var distance = (Player.Instance.transform.position - enemy.transform.position).magnitude;
                    if (distance < distanceFromPlayer)
                    {
                        enemy.Hurt(Global.AbilityDamage.Value);
                    }
                }
            }
        }
    }
}