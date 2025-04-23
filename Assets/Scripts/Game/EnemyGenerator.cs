using System;
using UnityEngine;
using QFramework;
using Random = UnityEngine.Random;

namespace ProjectSurvival
{
    [Serializable]
    public class EnemyWave
    {
        public GameObject enemyPrefab;
        public int durationSeconds = 1;
        public int enemyCount = 10;

    }
    public partial class EnemyGenerator : ViewController
    {
        
        private float currentTime = 0;
        private Player _player;
        private float distance = 10;

        private void Start()
        {
            _player = Player.Instance;
        }

        private void Update()
        {
            currentTime += Time.deltaTime;
            if (_player)
            {
                if (currentTime >= 0.5f)
                {
                    currentTime = 0;
                    float randomAngle = Random.Range(0, 360f);
                    float randomRadian = randomAngle * Mathf.Deg2Rad;
                    Vector3 direction = new Vector3(Mathf.Cos(randomRadian), Mathf.Sin(randomRadian));
                    Vector3 generPosition = _player.transform.position + direction * distance;

                    mEnemy.Instantiate()
                        .Position(generPosition)
                        .Show();
                }
            }
        }
    }
}