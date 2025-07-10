/****************************************************************************
 * 2025.7 GRAVEROBBER-PC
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

		public void Clear()
		{
			CoinUpgradeItremRoot = null;
			coinCountText = null;
			btnClose = null;
			btnUpgradeTemplate = null;
		}

		public override string ComponentName
		{
			get { return "CoinUpgradePanel";}
		}
	}
}
