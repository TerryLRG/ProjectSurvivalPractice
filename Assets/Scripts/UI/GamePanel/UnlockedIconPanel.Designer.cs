/****************************************************************************
 * 2025.7 GRAVEROBBER-PC
 ****************************************************************************/

using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace ProjectSurvival
{
	public partial class UnlockedIconPanel
	{
		[SerializeField] public UnityEngine.UI.Image UnlockedIconTemp;
		[SerializeField] public RectTransform UnlockedRoot;

		public void Clear()
		{
			UnlockedIconTemp = null;
			UnlockedRoot = null;
		}

		public override string ComponentName
		{
			get { return "UnlockedIconPanel";}
		}
	}
}
