using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace ProjectSurvival
{
	// Generate Id:03053c6f-8689-4ffc-b0b5-ba9325d47dac
	public partial class GamePanel
	{
		public const string Name = "GamePanel";
		
		[SerializeField]
		public UnityEngine.UI.Text HPText;
		[SerializeField]
		public UnityEngine.UI.Text ExpText;
		[SerializeField]
		public UnityEngine.UI.Text LevelText;
		[SerializeField]
		public UnityEngine.UI.Text timeText;
		[SerializeField]
		public UnityEngine.UI.Text enemyCountText;
		[SerializeField]
		public UnityEngine.UI.Text CoinCountText;
		[SerializeField]
		public UnityEngine.UI.Button btnUpgradeDamage;
		[SerializeField]
		public UnityEngine.UI.Button btnUpgradeDuration;
		
		private GamePanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			HPText = null;
			ExpText = null;
			LevelText = null;
			timeText = null;
			enemyCountText = null;
			CoinCountText = null;
			btnUpgradeDamage = null;
			btnUpgradeDuration = null;
			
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
