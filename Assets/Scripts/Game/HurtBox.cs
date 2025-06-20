using UnityEngine;
using QFramework;

namespace ProjectSurvival
{
	public partial class HurtBox : GamePlayObject
	{
		private Collider2D _collider;

		private void Awake()
		{
			_collider = GetComponent<Collider2D>();
		}
		public Enemy Owner;
		void Start()
		{
			if (Owner==null)
			{
				Owner = transform.parent.gameObject.GetComponent<Enemy>();
			}
		}

		protected override Collider2D Collider => _collider;
	}
}
