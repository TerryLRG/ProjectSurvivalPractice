/****************************************************************************
 * 2025.7 GRAVEROBBER-PC
 ****************************************************************************/

using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace ProjectSurvival
{
	public partial class LevelUpPanel
	{
		[SerializeField] public UnityEngine.UI.Button LevelUpTemplate;
		[SerializeField] public UnityEngine.UI.Image Icon;
		[SerializeField] public RectTransform LevelUpRoot;

		public void Clear()
		{
			LevelUpTemplate = null;
			Icon = null;
			LevelUpRoot = null;
		}

		public override string ComponentName
		{
			get { return "LevelUpPanel";}
		}
	}
}
