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
					CameraController.instance.ShakeCamera();
					foreach (var enemyObj in GameObject.FindGameObjectsWithTag("Enemy"))
					{
						var enemy = enemyObj.GetComponent<Enemy>();
						if (enemy && enemy.gameObject.activeSelf)
						{
							enemy.Hurt(enemy.hp);
						}
					}
					gameObject.DestroySelfGracefully();
				}
			}).UnRegisterWhenGameObjectDestroyed(gameObject);
		}
	}
}
