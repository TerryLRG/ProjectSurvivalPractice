using System;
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
			ActionKit.OnUpdate.Register(() =>
			{
				if (Input.GetKeyDown(KeyCode.Space))
				{
					this.CloseSelf();
					SceneManager.LoadScene("SampleScene");
				}
			}).UnRegisterWhenGameObjectDestroyed(gameObject);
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
