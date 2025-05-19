using System;
using UnityEngine;
using QFramework;
using Unity.VisualScripting;
using UnityEngine.Rendering.Universal;

namespace ProjectSurvival
{
	public partial class SimpleCircle : ViewController
	{
		[SerializeField]private float radius = 5f;
		[SerializeField]private float rotationSpeed = 100f;
		private float angle = 0f;
		[SerializeField]private bool isInvert = false;
		private CircleCollider2D _circleCollider2D;
		private void Update()
		{
			if (isInvert)
			{
				rotationSpeed = -rotationSpeed;
				isInvert = false;
			}
			angle += rotationSpeed * Time.deltaTime;
			float x = Player.Instance.transform.position.x + Mathf.Cos(angle * Mathf.Deg2Rad) * radius;
			float y = Player.Instance.transform.position.y + Mathf.Sin(angle * Mathf.Deg2Rad) * radius;
			transform.position = new Vector3(x, y, transform.position.z);
		}

		void Start()
		{
			
			Circle.OnTriggerEnter2DEvent((other) =>
			{
				var hurtBox = other.transform.GetComponent<HurtBox>();
				if (hurtBox && hurtBox.transform.parent.gameObject.CompareTag("Enemy"))
				{
					hurtBox.Owner.Hurt(2);
				}
			}).UnRegisterWhenGameObjectDestroyed(gameObject);
		}
	}
}
