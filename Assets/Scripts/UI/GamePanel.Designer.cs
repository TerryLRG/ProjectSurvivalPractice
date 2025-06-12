using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace ProjectSurvival
{
	// Generate Id:bd1e08cf-622b-4e35-a193-cad8d2c7e1ee
	public partial class GamePanel
	{
		public const string Name = "GamePanel";
		
		[SerializeField]
		public UnityEngine.UI.Text LevelText;
		[SerializeField]
		public UnityEngine.UI.Text timeText;
		[SerializeField]
		public UnityEngine.UI.Text enemyCountText;
		[SerializeField]
		public UnityEngine.UI.Text CoinCountText;
		[SerializeField]
		public LevelUpPanel LevelUpPanel;
		[SerializeField]
		public UnityEngine.UI.Image expValue;
		[SerializeField]
		public UnityEngine.UI.Image ScreenFlashImage;
		
		private GamePanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			LevelText = null;
			timeText = null;
			enemyCountText = null;
			CoinCountText = null;
			LevelUpPanel = null;
			expValue = null;
			ScreenFlashImage = null;
			
			mData = null;
		}
		
		public GamePanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		GamePanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new GamePanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
