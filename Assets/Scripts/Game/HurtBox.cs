using UnityEngine;
using QFramework;

namespace ProjectSurvival
{
	public partial class HurtBox : ViewController
	{
		public Enemy Owner;
		void Start()
		{
			if (Owner==null)
			{
				Owner = transform.parent.gameObject.GetComponent<Enemy>();
			}
		}
	}
}
