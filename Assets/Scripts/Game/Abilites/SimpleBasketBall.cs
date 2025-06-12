using System.Collections.Generic;
using UnityEngine;
using QFramework;

namespace ProjectSurvival
{
	public partial class SimpleBasketBall : ViewController
	{
		private List<BasketBall> _basketBalls = new List<BasketBall>();
		void Start()
		{
			Global.SimpleBasketBallCount.RegisterWithInitValue(count =>
			{
				if (_basketBalls.Count<count)
				{
					_basketBalls.Add(Ball.InstantiateWithParent(this)
						.SyncPosition2DFrom(this)
						.Show()
					);		
				}
			}).UnRegisterWhenGameObjectDestroyed(gameObject);
			
		}
	}
}
