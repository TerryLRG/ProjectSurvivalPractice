using System;
using UnityEngine;
using QFramework;
using UnityEngine.Serialization;
using Object = System.Object;

namespace ProjectSurvival
{
	public partial class SimpleAbility : ViewController
	{
		[SerializeField] private float distanceFromPlayer = 5;
		[SerializeField] private float currentScenes = 1.5f;
		
		void Start()
		{
			// Code Here
			
		}
		
		private void Update()
		{
			currentScenes += Time.deltaTime;
			if (currentScenes>1.5f)
			{
				currentScenes = 0f;
				var enemies = FindObjectsByType<Enemy>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
				foreach (var enemy in enemies)
				{
					var distance = (Player.Instance.transform.position-enemy.transform.position).magnitude;
					if (distance<distanceFromPlayer)
					{
						Debug.Log($"distance:{distance},distanceFromPlayer{distanceFromPlayer}");
						Color origionalColor = enemy.Sprite.color;
						enemy.Sprite.color = Color.red;
						ActionKit.Delay(0.1f, () =>
						{
							enemy.Sprite.color = origionalColor;
						}).StartGlobal();
					}
				}
			}
		}
	}
}
