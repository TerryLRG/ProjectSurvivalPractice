using System;
using System.Collections;
using UnityEngine;
using QFramework;

namespace ProjectSurvival
{
	public partial class GameStartController : ViewController
	{
		private void Awake()
		{

		}

		IEnumerator Start()
		{
						
			yield return ResKit.InitAsync();

			UIKit.OpenPanel<GameStartPanel>();
		}
	}
}
