/****************************************************************************
 * 2025.7 GRAVEROBBER-PC
 ****************************************************************************/

using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace ProjectSurvival
{
	public partial class AchievementPanel
	{
		[SerializeField] public UnityEngine.UI.Button btnClose;
		[SerializeField] public UnityEngine.UI.Button AchievementItemTemplate;
		[SerializeField] public RectTransform AchievementItemRoot;

		public void Clear()
		{
			btnClose = null;
			AchievementItemTemplate = null;
			AchievementItemRoot = null;
		}

		public override string ComponentName
		{
			get { return "AchievementPanel";}
		}
	}
}
