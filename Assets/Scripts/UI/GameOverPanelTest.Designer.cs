using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace ProjectSurvival
{
	// Generate Id:dac46846-e3d0-4de1-bc42-c22f9eec47de
	public partial class GameOverPanelTest
	{
		public const string Name = "GameOverPanelTest";
		
		[SerializeField]
		public UnityEngine.UI.Button btnGamestart;
		
		private GameOverPanelTestData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			btnGamestart = null;
			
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
