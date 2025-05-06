using UnityEngine;
using QFramework;

namespace ProjectSurvival
{
	public partial class MyHp : ViewController
	{
		void Start()
		{
			gameObject.OnTriggerEnter2DEvent((other) =>
			{
				if (other.GetComponent<CollectableArea>())
				{
					if (Global.Hp.Value==Global.MaxHp.Value)
					{
						
					}
					else
					{
						AudioKit.PlaySound("HP");
						Global.Hp.Value++;
						gameObject.DestroySelfGracefully();	
					}
				}
			}).UnRegisterWhenGameObjectDestroyed(gameObject);
		}
	}
}
