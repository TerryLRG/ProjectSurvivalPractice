/****************************************************************************
 * 2025.6 GRAVEROBBER-PC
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

		public void Clear()
		{
			BtnConfirm = null;
			Content = null;
		}

		public override string ComponentName
		{
			get { return "TreasurePanel";}
		}
	}
}
