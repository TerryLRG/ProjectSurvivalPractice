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
                            if (Global.Hp.Value <= 0)
                            {
                                if (Global.Hp.Value < 0)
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
            Global.Hp.RegisterWithInitValue((hp) => { HpValue.fillAmount = (float)hp / Global.MaxHp.Value; });
            Global.MaxHp.RegisterWithInitValue((maxhp) => { HpValue.fillAmount = (float)Global.Hp.Value / maxhp; });
        }

        private void Update()
        {
            var horizontal = Input.GetAxisRaw("Horizontal");
            var vertical = Input.GetAxisRaw("Vertical");
            var targetVelocity = new Vector2(horizontal, vertical).normalized * (speed * Global.MovementSpeedRate.Value);
            SelfRigidbody2D.velocity =
                Vector2.Lerp(SelfRigidbody2D.velocity, targetVelocity, 1 - Mathf.Exp(-Time.deltaTime * 5));
        }

        private void FixedUpdate()
        {
        }
    }
}