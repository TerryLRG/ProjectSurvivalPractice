using System;
using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace ProjectSurvival
{
	// Generate Id:9656b10d-e390-485e-b6aa-54b626949720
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
