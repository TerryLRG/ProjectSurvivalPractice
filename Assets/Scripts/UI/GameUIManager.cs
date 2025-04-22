using System;
using QFramework;
using UnityEngine;

namespace ProjectSurvival
{
    public class GameUIManager:MonoBehaviour
    {
        private void Start()
        {
            UIKit.OpenPanel<GamePanel>();
        }

        private void OnDestroy()
        {
            UIKit.ClosePanel<GamePanel>();
        }
    }
}