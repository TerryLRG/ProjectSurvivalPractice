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

        private Enemy _enemy;

        void Start()
        {
            _enemy = FindObjectOfType<Enemy>();
            // Code Here
        }

        private void Update()
        {
            currentSecond += Time.deltaTime;
            if (currentSecond > 1.5f)
            {
                currentSecond = 0f;
                var enemies = FindObjectsByType<Enemy>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
                foreach (var enemy in enemies)
                {
                    var distance = (Player.Instance.transform.position - enemy.transform.position).magnitude;
                    if (distance < distanceFromPlayer)
                    {
                        _enemy.hp--;
                        if (_enemy.hp <= 0)
                        {
                            UIKit.OpenPanel<GamePassPanel>();
                            continue;
                        }
                        // Debug.Log($"distance:{distance},distanceFromPlayer{distanceFromPlayer}");
                        Color origionalColor = enemy.Sprite.color;
                        enemy.Sprite.color = Color.red;
                        ActionKit.Delay(0.1f, () => { enemy.Sprite.color = origionalColor; }).StartGlobal();
                    }
                }
            }
        }
    }
}