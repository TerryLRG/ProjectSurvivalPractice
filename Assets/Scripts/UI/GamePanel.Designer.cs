using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace ProjectSurvival
{
	// Generate Id:1e713cb1-af93-4290-ae20-c9039f78900b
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
		
		private GamePanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			LevelText = null;
			timeText = null;
			enemyCountText = null;
			CoinCountText = null;
			LevelUpPanel = null;
			expValue = null;
			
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
