using UnityEngine;
using QFramework;

namespace ProjectSurvival
{
	public partial class Coin : ViewController
	{
		void Start()
		{
			gameObject.OnTriggerEnter2DEvent((collider) =>
			{
				if (collider.GetComponent<CollectableArea>())
				{
					AudioKit.PlaySound("Coin");
					Global.Coin.Value++;
					gameObject.DestroySelfGracefully();
				}
			}).UnRegisterWhenGameObjectDestroyed(gameObject);
		}
	}
}
