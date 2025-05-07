using System;
using UnityEngine;
using QFramework;

namespace ProjectSurvival
{
    public partial class Enemy : ViewController
    {
        [SerializeField] private float moveSpeed = 1f;
        [HideInInspector] public float hp = 3;

        void Start()
        {
            hp = 3;
            // Code Here
            EnemyGenerator.EnemyCount.Value++;
        }

        private void OnDestroy()
        {
            EnemyGenerator.EnemyCount.Value--;
        }

        private void FixedUpdate()
        {
            if (Player.Instance)
            {
                var direction = (Player.Instance.transform.position - transform.position).normalized;
                SelfRigidbody2D.velocity = direction * moveSpeed;
            }
            else
            {
                SelfRigidbody2D.velocity = Vector2.zero;
            }
        }

        private void Update()
        {
            

            if (hp <= 0)
            {
                Global.GeneratePowerUp(transform);
                gameObject.DestroySelfGracefully();
            }
        }

        private bool _ignoreHurt = false;

        public void Hurt(float hurtValue)
        {
            if (_ignoreHurt)
            {
                return;
            }
            _ignoreHurt = true;
            Color origionalColor = Sprite.color;
            Sprite.color = Color.red;
            AudioKit.PlaySound("Hit");
            ActionKit.Delay(0.2f, () =>
            {
                hp -= hurtValue;
                FloatingTextController.PlayText(transform.position+Vector3.up*0.5f,hurtValue.ToString());
                Sprite.color = origionalColor;
                _ignoreHurt = false;
            }).Start(this);
        }
    }
}