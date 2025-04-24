using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace ProjectSurvival
{
	// Generate Id:57e6737c-7fb9-4754-bd43-30cda54e72c8
	public partial class GamePanel
	{
		public const string Name = "GamePanel";
		
		[SerializeField]
		public UnityEngine.UI.Text ExpText;
		[SerializeField]
		public UnityEngine.UI.Text LevelText;
		[SerializeField]
		public UnityEngine.UI.Text timeText;
		[SerializeField]
		public UnityEngine.UI.Text enemyCountText;
		[SerializeField]
		public UnityEngine.UI.Button btnUpgradeDamage;
		[SerializeField]
		public UnityEngine.UI.Button btnUpgradeDuration;
		
		private GamePanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			ExpText = null;
			LevelText = null;
			timeText = null;
			enemyCountText = null;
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
