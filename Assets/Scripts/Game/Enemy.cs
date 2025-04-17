using System;
using UnityEngine;
using QFramework;

namespace ProjectSurvival
{
	public partial class Enemy : ViewController
	{
		[SerializeField] private float moveSpeed = 2f;

		void Start()
		{
			// Code Here
		}

		private void Update()
		{
			if (Player.Instance)
			{
				var direction = (Player.Instance.transform.position - transform.position).normalized;
				transform.Translate(direction * Time.deltaTime * moveSpeed);
			}
		}
	}
}
