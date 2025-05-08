/****************************************************************************
 * 2025.5 GRAVEROBBER-PC
 ****************************************************************************/

using UnityEngine;
using UnityEngine.UI;
using QFramework;

namespace ProjectSurvival
{
	public partial class CoinUpgradePanel
	{
		[SerializeField] public RectTransform CoinUpgradeItremRoot;
		[SerializeField] public UnityEngine.UI.Text coinCountText;
		[SerializeField] public UnityEngine.UI.Button btnClose;
		[SerializeField] public UnityEngine.UI.Button btnUpgradeTemplate;
		[SerializeField] public UnityEngine.UI.Text InfoText;

		public void Clear()
		{
			CoinUpgradeItremRoot = null;
			coinCountText = null;
			btnClose = null;
			btnUpgradeTemplate = null;
			InfoText = null;
		}

		public override string ComponentName
		{
			get { return "CoinUpgradePanel";}
		}
	}
}
