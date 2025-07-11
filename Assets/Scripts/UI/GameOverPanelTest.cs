using System;
using QAssetBundle;
using UnityEngine;
using UnityEngine.UI;
using QFramework;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;

namespace ProjectSurvival
{
	public class GameOverPanelTestData : UIPanelData
	{
	}
	public partial class GameOverPanelTest : UIPanel
	{
		protected override void OnInit(IUIData uiData = null)
		{
			mData = uiData as GameOverPanelTestData ?? new GameOverPanelTestData();
			// please add init code here
			
			Time.timeScale = 0;
			btnGamestart.onClick.AddListener(() =>
			{
				AudioKit.PlaySound(Buttonclick_wav.ButtonClick);
				SceneManager.LoadScene("GameStartScene");
				Global.ResetData();
				CloseSelf();
			});
		}
		
		protected override void OnOpen(IUIData uiData = null)
		{
			
		}
		
		protected override void OnShow()
		{
		}
		
		protected override void OnHide()
		{
		}
		
		protected override void OnClose()
		{
			Time.timeScale = 1;
		}

		// private void Update()
		// {
		// 	if (Input.GetKeyDown(KeyCode.Space))
		// 	{
		// 		UIKit.ClosePanel<GameOverPanelTest>();
		// 		SceneManager.LoadScene("SampleScene");
		// 	}
		// }
	}
}
