using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//UI使うときは忘れずに。
using UnityEngine.UI;

public class PlayerHPBar : MonoBehaviour
{

    // 敵役のゲームオブジェクトの変数を宣言
    public GameObject EnemyObject;

    // オブジェクトが発射される対象
    public GameObject[] EnemyObjects;


    // 最大HP：ステージごとに管理できるようにpubicでグローバル化
    //int maxHp = 300;
    public int maxHp;

    // 現在のHP
    int currentHp;

    // Sliderを入れる
    public Slider slider;

    // HPバーを向かせる先のカメラを指定
    public Camera camera;

    


    void Start()
    {
        //Sliderを満タンにする。
        slider.value = 1;

        //現在のHPを最大HPと同じに。
        currentHp = maxHp;
        Debug.Log("Start currentHp : " + currentHp);

        // "Enemy"タグの付いたSceneでアクティブなゲームオブジェクトを検出する
        EnemyObjects = GameObject.FindGameObjectsWithTag("Enemy");
    }


    private void Update()
    {
        // 常にEnemyオブジェクトのHPバーをカメラ方向に表示する
        slider.transform.LookAt(camera.transform.position, Vector3.up);
    }


    //ColliderオブジェクトのIsTriggerにチェック入れること。
    private void OnTriggerEnter(Collider collider)
    {
        //Enemyタグのオブジェクトに触れると発動
        if (collider.gameObject.tag == "Bullet" || collider.gameObject.tag == "Bomb")
        {
            //ダメージは1～100の中でランダムに決める。
            //int damage = Random.Range(1, 100);
            int damage = 20;

            //現在のHPからダメージを引く
            currentHp = currentHp - damage;

            //最大HPにおける現在のHPをSliderに反映。
            //int同士の割り算は小数点以下は0になるので、
            //(float)をつけてfloatの変数として振舞わせる。
            slider.value = (float)currentHp / (float)maxHp; ;


                // ゲームオブジェクトのHPが0以下になった場合
                if (currentHp <= 0)
                {

                // Enemyオブジェクトを倒したら、スコアを1加算する
                GameObject.Find("ScoreManager").GetComponent<ScoreManager>().BeatEnemy();
                    
                // 対象のゲームオブジェクトをゲーム場面から取り除く
                Destroy(gameObject);

                }
        }
    }

    // ボタンが押された場合、今回呼び出される関数
    public void OnClick()
    {

        foreach (GameObject EnemyObject in EnemyObjects) {

            // Instantiate(生成したいGameObject, 位置, 姿勢);
            // Instantiate(EnemyObject, new Vector3(0, 0, 0), Quaternion.identity, parent);
            Instantiate(EnemyObject, EnemyObject.transform.position, EnemyObject.transform.rotation);

            // Sliderを満タンにする。
            slider.value = 1;

            // 現在のHPを最大HPと同じに設定
            currentHp = maxHp;

            // 移動させたいオブジェクトを取得
            GameObject obj = GameObject.Find("Enemy");

            // オブジェクトを移動
            obj.transform.Translate(1.0f, 0.0f, 0.0f);

        }
       
    }
}