using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace ProjectSurvival
{
	// Generate Id:056aca8e-42be-4cd7-9b39-5ff35ba41e8c
	public partial class GameStartPanel
	{
		public const string Name = "GameStartPanel";
		
		[SerializeField]
		public UnityEngine.UI.Button btnCoinUpgrade;
		[SerializeField]
		public UnityEngine.UI.Button btnAchievement;
		[SerializeField]
		public UnityEngine.UI.Button btnGameStart;
		[SerializeField]
		public CoinUpgradePanel CoinUpgradePanel;
		[SerializeField]
		public AchievementPanel AchievementPanel;
		
		private GameStartPanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			btnCoinUpgrade = null;
			btnAchievement = null;
			btnGameStart = null;
			CoinUpgradePanel = null;
			AchievementPanel = null;
			
			mData = null;
		}
		
		public GameStartPanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		GameStartPanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new GameStartPanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
