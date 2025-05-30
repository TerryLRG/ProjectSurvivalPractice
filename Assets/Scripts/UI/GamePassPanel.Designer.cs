using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace ProjectSurvival
{
	// Generate Id:f0675c8c-7175-4e19-94eb-7e43cc82fc29
	public partial class GamePassPanel
	{
		public const string Name = "GamePassPanel";
		
		[SerializeField]
		public UnityEngine.UI.Button btnGamestart;
		
		private GamePassPanelData mPrivateData = null;
		
		protected override void ClearUIComponents()
		{
			btnGamestart = null;
			
			mData = null;
		}
		
		public GamePassPanelData Data
		{
			get
			{
				return mData;
			}
		}
		
		GamePassPanelData mData
		{
			get
			{
				return mPrivateData ?? (mPrivateData = new GamePassPanelData());
			}
			set
			{
				mUIData = value;
				mPrivateData = value;
			}
		}
	}
}
