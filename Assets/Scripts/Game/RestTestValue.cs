using System;
using UnityEngine;
using QFramework;

namespace ProjectSurvival
{
    public partial class RestTestValue : ViewController
    {
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                Global.CoinPercent.Value = 0.1f;
                Global.ExpPercent.Value = 0.4f;
                Global.Coin.Value = 4;
                    
                Debug.Log($"已重置！\r\nCoinPercent:{Global.CoinPercent.Value}" +
                          $"\r\nExpPercent:{Global.ExpPercent.Value}"+
                          $"\r\nCoin:{Global.Coin.Value}" );
            }

            if (Input.GetKeyDown(KeyCode.Z))
            {
                
                //测试用生成炸弹
                GeneratePowerUpManager.Instance.Bomb.Instantiate()
                    .Position(GameObject.FindWithTag("Player").transform.position+Vector3.left*2)
                    .Show();
            }
            if (Input.GetKeyDown(KeyCode.E))
            {
                
                //测试用生成炸弹
                GeneratePowerUpManager.Instance.PickAllExp.Instantiate()
                    .Position(GameObject.FindWithTag("Player").transform.position+Vector3.left*2)
                    .Show();
            }
        }
    }
}