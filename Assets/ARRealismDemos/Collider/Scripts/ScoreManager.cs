using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine.UI;


public class ScoreManager : MonoBehaviour
{
    // Textオブジェクト
    public GameObject score_object = null;

    // スコア変数
    public int score_num = 0;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       
    }

    // Enemyオブジェクトを倒した時にスコアを1ずつ上昇させる
    public void BeatEnemy()
    {
        // オブジェクトからTextコンポーネントを取得
        Text score_text = score_object.GetComponent<Text>();

        // スコア変数に1を加算する
        score_num = score_num + 1;

        // テキストの表示を入れ替える
        score_text.text = "Score:" + score_num;

        // スコアが10を超えたら、「GAME CLEAR」のメッセージを表示する
        if (score_num>=10)
        {
            // "GameClearText"と名付けたGameObjectにつけたコンポーネント(クラス)のGameClearメソッドを実行
            GameObject.Find("GameManager").GetComponent<GameManager>().GameClear();
        }
    }
}
