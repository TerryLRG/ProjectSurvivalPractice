using System;
using UnityEngine;
using QFramework;
using Unity.VisualScripting;

namespace ProjectSurvival
{
    public partial class Player : ViewController
    {
        [SerializeField] private float speed = 5f;
        public static Player Instance;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Instance.DestroySelfGracefully();
            }
        }

        void Start()
        {
            hurtBox.OnTriggerEnter2DEvent(collider2D =>
                {
                    var hitbox = collider2D.GetComponent<HitBox>();
                    if (hitbox)
                    {
                        if (hitbox.ParentObject.CompareTag("Enemy"))
                        {
                            AudioKit.PlaySound("Die");
                            gameObject.DestroySelfGracefully();
                            UIKit.OpenPanel<GameOverPanelTest>();
                        }
                    }
                })
                .UnRegisterWhenGameObjectDestroyed(gameObject);
        }

        private void Update()
        {
            var horizontal = Input.GetAxis("Horizontal");
            var vertical = Input.GetAxis("Vertical");
            var direction = new Vector2(horizontal, vertical);

            SelfRigidbody2D.velocity = direction * speed;
        }

        private void FixedUpdate()
        {
        }

        
    }
}