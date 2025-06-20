using System;
using UnityEngine;
using QFramework;

namespace ProjectSurvival
{
	public partial class Exp : GamePlayObject
	{
		private Collider2D _collider;

		private void Awake()
		{
			_collider = GetComponent<Collider2D>();
		}
		void Start()
		{
			gameObject.OnTriggerEnter2DEvent((other) =>
			{
				if (other.GetComponent<CollectableArea>())
				{
					AudioKit.PlaySound("Exp");
					Global.Experience.Value++;
					gameObject.DestroySelfGracefully();
				}
			}).UnRegisterWhenGameObjectDestroyed(gameObject);
		}

		protected override Collider2D Collider => _collider;
	}
}
