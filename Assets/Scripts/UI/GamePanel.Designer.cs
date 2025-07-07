using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace ProjectSurvival
{
	// Generate Id:5040682a-9725-4f59-a5ad-2b9cb6af3b8d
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
		[SerializeField]
		public TreasurePanel TreasurePanel;
		[SerializeField]
		public UnlockedIconPanel UnlockedIconPanel;
		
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
			TreasurePanel = null;
			UnlockedIconPanel = null;
			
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
