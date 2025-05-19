/****************************************************************************
 * 2025.5 GRAVEROBBER-PC
 ****************************************************************************/

using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace ProjectSurvival
{
	public partial class LevelUpPanel
	{
		[SerializeField] public RectTransform LevelUpRoot;
		[SerializeField] public UnityEngine.UI.Button btnUpgradeDamage;
		[SerializeField] public UnityEngine.UI.Button btnUpgradeDuration;
		[SerializeField] public UnityEngine.UI.Button LevelUpTemplate;

		public void Clear()
		{
			LevelUpRoot = null;
			btnUpgradeDamage = null;
			btnUpgradeDuration = null;
			LevelUpTemplate = null;
		}

		public override string ComponentName
		{
			get { return "LevelUpPanel";}
		}
	}
}
