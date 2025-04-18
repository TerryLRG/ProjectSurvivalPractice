using System;
using UnityEngine;
using QFramework;

namespace ProjectSurvival
{
	public partial class Enemy : ViewController
	{
		[SerializeField] private float moveSpeed = 2f;
		[HideInInspector]public float hp;
		void Start()
		{
			// Code Here
			hp = 3;
		}

		private void Update()
		{
			if (Player.Instance)
			{
				var direction = (Player.Instance.transform.position - transform.position).normalized;
				transform.Translate(direction * Time.deltaTime * moveSpeed);
			}

			if (hp<=0)
			{
				Destroy(this.gameObject);
				
			}
		}
	}
}
