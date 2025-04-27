using System;
using UnityEngine;
using QFramework;

namespace ProjectSurvival
{
	public partial class GameStartController : ViewController
	{
		private void Awake()
		{
			ResKit.Init();
		}

		void Start()
		{
			UIKit.OpenPanel<GameStartPanel>();
		}
	}
}
