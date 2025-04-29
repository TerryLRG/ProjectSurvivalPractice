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

		void Start()
		{
			UIKit.OpenPanel<GameStartPanel>();
		}
	}
}
