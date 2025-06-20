using UnityEngine;
using QFramework;

namespace ProjectSurvival
{
	public partial class HitBox : GamePlayObject
	{
		private Collider2D _collider;

		private void Awake()
		{
			_collider = GetComponent<Collider2D>();
		}
		public GameObject ParentObject;
		void Start()
		{
			if (!ParentObject)
			{
				ParentObject = transform.parent.gameObject;
			}
		}

		protected override Collider2D Collider => _collider;
	}
}
