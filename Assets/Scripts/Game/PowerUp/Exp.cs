using System;
using UnityEngine;
using QFramework;

namespace ProjectSurvival
{
	public partial class Exp : ViewController
	{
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
	}
}
