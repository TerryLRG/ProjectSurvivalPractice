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
                            Global.Hp.Value--;
                            if (Global.Hp.Value<=0)
                            {
                                if (Global.Hp.Value<0)
                                {
                                    Global.Hp.Value = 0;
                                }
                                UIKit.OpenPanel<GameOverPanelTest>();
                                gameObject.DestroySelfGracefully();
                                AudioKit.PlaySound("Die");
                            }
                            else
                            {
                                AudioKit.PlaySound("Hurt");
                            }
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