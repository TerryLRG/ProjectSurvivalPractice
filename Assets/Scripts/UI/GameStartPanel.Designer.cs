using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace ProjectSurvival
{
	// Generate Id:a92afe42-a767-4a88-a05a-093d65248e08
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
