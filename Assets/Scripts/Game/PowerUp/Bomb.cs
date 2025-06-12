using UnityEngine;
using QFramework;

namespace ProjectSurvival
{
	public partial class Bomb : ViewController
	{
		void Start()
		{
			gameObject.OnTriggerEnter2DEvent((other) =>
			{
				if (other.GetComponent<CollectableArea>())
				{
					AudioKit.PlaySound("Bomb");
					GamePanel.FlashScreen.Trigger();
					CameraController.instance.ShakeCamera();
					foreach (var enemyObj in GameObject.FindGameObjectsWithTag("Enemy"))
					{
						var enemy = enemyObj.GetComponent<Enemy>();
						if (enemy && enemy.gameObject.activeSelf)
						{
							enemy.Hurt(Global.SimpleBombDamage.Value);
						}
					}
					gameObject.DestroySelfGracefully();
				}
			}).UnRegisterWhenGameObjectDestroyed(gameObject);
		}
	}
}
