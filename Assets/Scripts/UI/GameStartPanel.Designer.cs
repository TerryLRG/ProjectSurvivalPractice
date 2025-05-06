using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace ProjectSurvival
{
	// Generate Id:e94a064a-c3be-4f75-bf67-230ad95db166
	public partial class GameStartPanel
	{
		public const string Name = "GameStartPanel";
		
		[SerializeField]
		public UnityEngine.UI.Button btnCoinUpgrade;
		[SerializeField]
		public UnityEngine.UI.Button btnGameStart;
		[SerializeField]
		public RectTransform CoinUpgradePanel;
		[SerializeField]
		public RectTransform ShowHideWithCoinCount;
		[SerializeField]
		public UnityEngine.UI.Button btnExpPercentUpgrade;
		[SerializeField]
		public UnityEngine.UI.Button btnCoinPercentUpgrade;
		[SerializeField]
		public UnityEngine.UI.Text expPercentText;
		[SerializeField]
		public UnityEngine.UI.Text coinPercentText;
		[SerializeField]
		public UnityEngine.UI.Button btnMaxHpUpgrade;
		[SerializeField]
		public UnityEngine.UI.Text currentMaxHpText;
		[SerializeField]
		public UnityEngine.UI.Button btnClose;
		[SerializeField]
		public UnityEngine.UI.Text coinCountText;
		
		private GameStartPanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			btnCoinUpgrade = null;
			btnGameStart = null;
			CoinUpgradePanel = null;
			ShowHideWithCoinCount = null;
			btnExpPercentUpgrade = null;
			btnCoinPercentUpgrade = null;
			expPercentText = null;
			coinPercentText = null;
			btnMaxHpUpgrade = null;
			currentMaxHpText = null;
			btnClose = null;
			coinCountText = null;
			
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
