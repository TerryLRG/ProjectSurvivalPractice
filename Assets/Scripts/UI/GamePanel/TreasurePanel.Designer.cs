/****************************************************************************
 * 2025.7 GRAVEROBBER-PC
 ****************************************************************************/

using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace ProjectSurvival
{
	public partial class TreasurePanel
	{
		[SerializeField] public UnityEngine.UI.Button BtnConfirm;
		[SerializeField] public UnityEngine.UI.Text Content;
		[SerializeField] public UnityEngine.UI.Image Icon;

		public void Clear()
		{
			BtnConfirm = null;
			Content = null;
			Icon = null;
		}

		public override string ComponentName
		{
			get { return "TreasurePanel";}
		}
	}
}
