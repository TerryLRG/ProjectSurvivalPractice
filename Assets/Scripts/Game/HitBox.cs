using UnityEngine;
using QFramework;

namespace ProjectSurvival
{
	public partial class HitBox : ViewController
	{
		public GameObject ParentObject;
		void Start()
		{
			if (!ParentObject)
			{
				ParentObject = transform.parent.gameObject;
			}
		}
	}
}
