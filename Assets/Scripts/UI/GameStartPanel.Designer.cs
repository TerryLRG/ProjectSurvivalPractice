using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace ProjectSurvival
{
	// Generate Id:f3102060-d927-4a08-b26e-5f4eafb9d733
	public partial class GameStartPanel
	{
		public const string Name = "GameStartPanel";
		
		[SerializeField]
		public UnityEngine.UI.Button btnCoinUpgrade;
		[SerializeField]
		public UnityEngine.UI.Button btnGameStart;
		[SerializeField]
		public CoinUpgradePanel CoinUpgradePanel;
		
		private GameStartPanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			btnCoinUpgrade = null;
			btnGameStart = null;
			CoinUpgradePanel = null;
			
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
