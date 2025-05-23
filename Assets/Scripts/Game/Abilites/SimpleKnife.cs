using System;
using System.Linq;
using UnityEngine;
using QFramework;

namespace ProjectSurvival
{
    public partial class SimpleKnife : ViewController
    {
        private float intervalTime = 0f;
        private float knifeSpeed = 10;

        private void Update()
        {
            intervalTime += Time.deltaTime;
            if (intervalTime > 1f)
            {
                intervalTime = 0;
                Knife.InstantiateWithParent(transform)
                    .Show()
                    .Self(self =>
                    {
                        var enemys = FindObjectsByType<Enemy>(FindObjectsInactive.Exclude,FindObjectsSortMode.None);
                        if (enemys.Length==0)
                        {
                            self.gameObject.DestroySelfGracefully();
                            return;
                        }

                        var enemy = enemys.First();
                        var rigidbody2d = self.GetComponent<Rigidbody2D>();
                        var knifeDirection = (enemy.transform.position - Player.Instance.transform.position).normalized;
                        rigidbody2d.velocity = knifeDirection * knifeSpeed;
                        float angle = Vector2.SignedAngle(Vector2.up, knifeDirection);
                        self.transform.rotation = Quaternion.AngleAxis(angle,Vector3.forward);
                        self.OnTriggerEnter2DEvent(other =>
                        {
                            var enemy = GetEnemy(other.gameObject);
                            if (enemy)
                            {
                                enemy.Hurt(5);
                                self.gameObject.DestroySelfGracefully();
                            }
                        }).UnRegisterWhenGameObjectDestroyed(self.gameObject);
                        ActionKit.OnUpdate.Register(() =>
                        {
                            //小刀距离过远时销毁
                            if (Player.Instance)
                            {
                                var distance = (Player.Instance.transform.position - self.transform.position).magnitude;
                                if (distance > 20)
                                {
                                    self.gameObject.DestroySelfGracefully();
                                }
                            }
                        }).UnRegisterWhenGameObjectDestroyed(self);
                    });
            }
        }

        private static Enemy GetEnemy(GameObject gameObject)
        {
            var hurtBox = gameObject.GetComponent<HurtBox>();
            if (hurtBox)
            {
                if (hurtBox.Owner.CompareTag("Enemy"))
                {
                    return hurtBox.Owner;
                }
            }
            return null;
        }
    }
}