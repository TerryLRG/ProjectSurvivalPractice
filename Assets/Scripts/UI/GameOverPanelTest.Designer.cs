using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace ProjectSurvival
{
	// Generate Id:d56f9993-7381-4b0b-aacd-626ca72915b6
	public partial class GameOverPanelTest
	{
		public const string Name = "GameOverPanelTest";
		
		
		private GameOverPanelTestData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			
			mData = null;
		}
		
		public GameOverPanelTestData Data
		{
			get
			{
				return mData;
			}
		}
		
		GameOverPanelTestData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new GameOverPanelTestData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
