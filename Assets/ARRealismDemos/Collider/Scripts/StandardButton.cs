
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class StandardButton : MonoBehaviour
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
        SceneManager.LoadScene("Standard");
    }

    // ボタンが押されたら実行される関数
    // メインのゲームシーンへゲームステージの切り替えを行う
    public void StandardGame()
    {
        // GameSceneをロード
        SceneManager.LoadScene("Standard");
    }

}
