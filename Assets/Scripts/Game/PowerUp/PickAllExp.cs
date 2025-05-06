using System;
using UnityEngine;
using QFramework;

namespace ProjectSurvival
{
    public partial class PickAllExp : ViewController
    {
        [SerializeField] private float moveSpeed = 5f;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponent<CollectableArea>())
            {
                var exps = Transform.FindObjectsByType<Exp>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
                foreach (var exp in exps)
                {
                    ActionKit.OnUpdate.Register(() =>
                    {
                        if (Player.Instance)
                        {
                            var direction = (Player.Instance.transform.position - exp.transform.position).normalized;
                            exp.transform.Translate(direction * Time.deltaTime * moveSpeed);
                        }
                    }).UnRegisterWhenGameObjectDestroyed(exp.gameObject);
                }

                AudioKit.PlaySound("GetAllExp");
                gameObject.DestroySelfGracefully();
            }
        }
    }
}