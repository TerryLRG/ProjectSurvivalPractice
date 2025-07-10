/****************************************************************************
 * 2025.7 GRAVEROBBER-PC
 ****************************************************************************/

using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace ProjectSurvival
{
	public partial class AchievementController
	{
		[SerializeField] public UnityEngine.UI.Image AchievementItem;
		[SerializeField] public UnityEngine.UI.Text Description;
		[SerializeField] public UnityEngine.UI.Text Title;
		[SerializeField] public UnityEngine.UI.Image Icon;

		public void Clear()
		{
			AchievementItem = null;
			Description = null;
			Title = null;
			Icon = null;
		}

		public override string ComponentName
		{
			get { return "AchievementController";}
		}
	}
}
