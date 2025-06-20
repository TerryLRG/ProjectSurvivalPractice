using UnityEngine;
using QFramework;

namespace ProjectSurvival
{
	public partial class MyHp : GamePlayObject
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

		protected override Collider2D Collider => _collider;
	}
}
