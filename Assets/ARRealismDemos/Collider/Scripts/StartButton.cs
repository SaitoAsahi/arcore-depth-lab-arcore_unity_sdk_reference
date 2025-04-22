
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class StartButton : MonoBehaviour
{

    private void Start()
    {
        // ボタンが押された時、StartGame関数を実行
        //gameObject.GetComponent<Button>().onClick.AddListener(StartGame);
    }

    private void Update()
    {
       
    }

    public void OnClick()
    {
        // GameSceneをロード
        SceneManager.LoadScene("Collider");
    }

        // ボタンが押されたら実行される関数
        // メインのゲームシーンへゲームステージの切り替えを行う
        public void StartGame()
    {
        // GameSceneをロード
        SceneManager.LoadScene("Collider");
    }

}
