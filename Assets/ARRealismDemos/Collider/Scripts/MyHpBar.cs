using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//UI使うときは忘れずに。
using UnityEngine.UI;


// Enemyオブジェクトと衝突した際にHPが減るように管理するクラス
public class MyHpBar : MonoBehaviour
{

    // 最大HPをinspectorで調整
    public int maxHp = 100;

    //ダメージはinspectorで管理
    public int enemyAttackPower = 5;

    // 現在のHP
    int currentHp;

    // SceneからSliderオブジェクトを読み込む
    public Slider slider;

    // カメラの動きを管理する
    Transform transformCamera;

    // カメラを揺らす時間の長さ、大きさ
    [SerializeField] float duration, magnitude;

    // 相対位置取得用
    Vector3 pos;

    //被ダメージ演出用ボード
    public Image damageBoard, deathStateBoard;




    // Start is called before the first frame update
    void Start()
    {

        // Sliderを満タンにする
        slider.value = 1;

        // 現在のHPを最大HPと同じにする
        currentHp = maxHp;

        //カメラのTransformを取得
        transformCamera = Camera.main.transform;

        //Playerからの相対位置を取得
        pos = transformCamera.localPosition;

}


    // ColliderオブジェクトのIsTriggerにチェック入れること。
    private void OnTriggerEnter(Collider collider)
    {

        // Enemyタグのオブジェクトに触れる or ミサイルが直撃すると発動
        if (collider.gameObject.tag == "Enemy" || collider.gameObject.tag == "EnemyBullet")
        {

            // 画面を点滅させるコルーチンの開始
            //StartCoroutine("damageFlashing");

            // カメラを揺らすコルーチンの開始
            //StartCoroutine(shakeCamera(duration, magnitude));

            // 現在のHPからダメージを減算する
            currentHp = currentHp - enemyAttackPower;

            // HPの増減を確認するために通知
            print("現在のHPは"+currentHp);

            // 最大HPにおける現在のHPをSliderに反映
            slider.value = (float)currentHp/(float)maxHp;
            // この(float)をつけていないとslider.valueが想定通りの結果にならなくて時間を要したので今後は要注意


            // ゲームオブジェクトのHPが0以下になった場合
            if (currentHp <= 0)
            {

                // "GameOverText"と名付けたGameObjectにつけたコンポーネント(クラス)のGameOverメソッドを実行
                GameObject.Find("GameManager").GetComponent<GameManager>().GameOver();

                // ゲームの終了を通知
                print("UserのHPが"+currentHp+"のためゲームを終了します。");

            }
        }
    }


    // 攻撃を受けた際のカメラ画面の点滅を管理する
    IEnumerator damageFlashing()
    {

        //被ダメージ演出用ボードを薄い赤色にする
        damageBoard.color = new Color(1f, 0f, 0f, 0.7f);

        //次の処理に移行するまでの待機時間
        yield return new WaitForSeconds(0.15f);

        //被ダメージ演出用ボードを透明にする
        damageBoard.color = Color.clear;
    }


    // 攻撃を受けた際のカメラ画面の衝撃を管理する
    IEnumerator shakeCamera(float duration, float magnitude)
    {
        //時間計測用
        var elapsed = 0f;

        //指定の時間を経過するまで
        while (elapsed < duration)
        {
            //カメラのXY(縦横)位置を動かす
            //transformCamera.localPosition = new Vector3(pos.x + Random.Range(-1f, 1f) * magnitude, pos.y + Random.Range(-1f, 1f) * magnitude, pos.z);

            // カメラの動かす方向を横方向のみにする
            transformCamera.localPosition = new Vector3(pos.x + Random.Range(-1f, 1f) * magnitude, pos.y, pos.z);

            //経過時間
            elapsed += Time.deltaTime;

            //次フレームで処理を再開。
            yield return null;
        }
        //揺れる前の位置にカメラを戻す
        transformCamera.localPosition = pos;
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
