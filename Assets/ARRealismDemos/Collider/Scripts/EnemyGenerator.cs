
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


// Enemyオブジェクトをランダムの位置に自動生成するメソッドを定義したクラス
public class EnemyGenerator : MonoBehaviour
{

    [Header("Set Enemy Prefab")]

    //敵プレハブ
    public GameObject enemyPrefab;


    [Header("Set Interval Min and Max")]

    //時間間隔の最小値
    [Range(1f, 3f)]
    public float minTime = 2f;

    //時間間隔の最大値
    [Range(5f, 10f)]
    public float maxTime = 5f;


    [Header("Set X Position Min and Max")]

    //X座標の最小値
    [Range(-10f, 0f)]
    public float xMinPosition = -10f;

    //X座標の最大値
    [Range(0f, 10f)]
    public float xMaxPosition = 10f;


    [Header("Set Y Position Min and Max")]

    //Y座標の最小値
    [Range(-10f, 0f)]
    public float yMinPosition = 0f;

    //Y座標の最大値
    [Range(0f, 20f)]
    public float yMaxPosition = 10f;


    [Header("Set Z Position Min and Max")]

    //Z座標の最小値
    [Range(10f, 20f)]
    public float zMinPosition = 10f;

    //Z座標の最大値
    [Range(20f, 30f)]
    public float zMaxPosition = 20f;

    //敵生成時間間隔
    private float interval;

    //経過時間
    private float time = 0f;


    [Header("Set Maximum Number of Enemies to generate")]
    // 発生させるEnemyオブジェクトの上限
    public int maxEnemyNumber = 15;

    // 生成したEnemyオブジェクトの個数
    public int generatedEnemyNumber;

    [SerializeField]
    GameObject[] enemyPrefabs;


    // デフォルトでは、spawnEnabledフラグをオフにする
    //public bool spawnEnabled = false;
    public bool spawnEnabled = true;

    // デフォルトでは、spawingフラグをオフにする
    bool spawning = false;



    // Start is called before the first frame update
    void Start()
    {
        /*
        //時間間隔を決定する
        //interval = GetRandomTime();

        // 生成したEnemyオブジェクトが上限を超えてない場合の処理を確認
        //if (maxEnemyNumber > generatedEnemyNumber)
        for (int i = 0; i == maxEnemyNumber; i++)
        {
            // タイマー(時間を計測して時間に基づいた場合分けの処理に使用する)
            //time += Time.deltaTime;


            //経過時間が生成時間になったとき(生成時間より大きくなったとき)
            //if (time > interval)
            //{

                //enemyをインスタンス化する(生成する)
                GameObject enemy = Instantiate(enemyPrefab);

                // 生成したEnemyオブジェクトカウンターに1を加算する
                //generatedEnemyNumber++;

                //生成した敵の位置をランダムに設定する
                enemy.transform.position = GetRandomPosition();

                //経過時間を初期化して再度時間計測を始める
                //time = 0f;

                //次に発生する時間間隔を決定する
                //interval = GetRandomTime();
                //interval = 5;
            //}
        }
        */
    }



    // Update is called once per frame
    void Update()
    {

        // フラグがオンになっている場合
        if (spawnEnabled)
        {
            // コルーチンを実行
            StartCoroutine("SpawnTimer");
        }

        /*
        if (generatedEnemyNumber < maxEnemyNumber) {

            // EnemyObjectを生成
            EnemyGenerate();

        }
        */
    }


    // Enemyオブジェクトを生成するメソッド
    public void EnemyGenerate() {

        //時間間隔を決定する
        interval = GetRandomTime();

        // Upadateにfor分やif文を書いても、フレームの生成時間毎に高速で条件やgeneratedEnemyNumberがリセットさせてゲームが無限に生成されてしまうから止めた
        // 生成したEnemyオブジェクトが上限を超えてない場合の処理を確認
        if (maxEnemyNumber > generatedEnemyNumber)
        //for (int i = 0; i == maxEnemyNumber; i++)
        {
            // タイマー(時間を計測して時間に基づいた場合分けの処理に使用する)
            time += Time.deltaTime;


            //経過時間が生成時間になったとき(生成時間より大きくなったとき)
            if (time > interval)
            {

                //enemyをインスタンス化する(生成する)
                GameObject enemy = Instantiate(enemyPrefab);

                // 生成したEnemyオブジェクトカウンターに1を加算する
                generatedEnemyNumber++;

                //生成した敵の位置をランダムに設定する
                enemy.transform.position = GetRandomPosition();

                //経過時間を初期化して再度時間計測を始める
                time = 0f;

                //次に発生する時間間隔を決定する
                //interval = GetRandomTime();
                interval = 5;

            }
        }

    }



    //ランダムな時間を生成する関数
    private float GetRandomTime()
    {
        return Random.Range(minTime, maxTime);
    }


    //ランダムな位置を生成する関数
    private Vector3 GetRandomPosition()
    {
        //それぞれの座標をランダムに生成する
        float x = Random.Range(xMinPosition, xMaxPosition);
        float y = Random.Range(yMinPosition, yMaxPosition);
        float z = Random.Range(zMinPosition, zMaxPosition);

        //Vector3型のPositionを返す
        return new Vector3(x, y, z);
    }



    // コルーチンを定義(非同期処理)
    IEnumerator SpawnTimer()
    {

        // spawningフラグがオフの場合
        if (!spawning)
        {

            // SpawnEnemyメソッドの戻り値(bool)がtrueの場合
            if (SpawnEnemy())
            {
                // spawningフラグをオンにする
                spawning = true;

                // コルーチンを停止させる時間をランダムに設定する
                float interval = Random.Range(minTime, maxTime);

                // 一定時間(interval)コルーチンの処理を停止する
                yield return new WaitForSeconds(interval);
                //yield return 3f;

                // spawningフラグをオフに再設定
                spawning = false;
            }


            // SpawnEnemyメソッドの戻り値(bool)がfalseの場合
            else
            {
                // 何も返さない
                yield return null;
            }
        }

        // 何も返さない
        yield return null;
    }



    // Enemyオブジェクトを生成するのかを判断するbool値（フラグ）を返り値にするメソッド
    bool SpawnEnemy()
    {

        // "Enemy"フラグがついたゲームオブジェクトを取得してリストに格納
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");


        // Enemyオブジェクトが最大個体数以上いる場合
        if (enemies.Length >= maxEnemyNumber)
        {
            // 生成可否フラグをオフにする
            // 特に何も処理をせずにメソッドの実行を終了
            return false;
        }


        // Enemyオブジェクトが最大個体数に満たない場合
        else
        {
            //enemyをインスタンス化する(生成する)
            //GameObject enemy = Instantiate(enemyPrefab);

            //生成した敵の位置をランダムに設定する
            //enemy.transform.position = GetRandomPosition();

            int choosedIndex = Random.Range(0, enemyPrefabs.Length);

            // ランダムにEnemyオブジェクトが発生する場所の差分を算出
            float diffPositionX = Random.Range(xMinPosition, xMaxPosition);

            // Enemyオブジェクトをが発生する場所の差分を現在値に足し算して作成
            Vector3 position = new Vector3(transform.position.x + diffPositionX, transform.position.y, transform.position.z);

            // Enemyオブジェクトを生成
            Instantiate(enemyPrefabs[choosedIndex], position, Quaternion.identity);

            // 生成可否フラグをオンにする
            return true;
        }
    }

}