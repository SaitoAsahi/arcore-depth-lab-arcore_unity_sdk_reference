using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{

    // 移動方向ベクトルが切り替わった直近の時刻
    private float latestDirectionChangeTime;

    // Enemyが動く方向が切り替わるまでにかかる時間
    private readonly float directionChangeTime = 3f;

    // 1秒間にEnemyが動く距離
    public float characterVelocity;

    // x-y-z方向の3要素ベクトルで1秒ごとに移動する方向を決定
    private Vector3 movementDirection;

    // 1秒で動く移動ベクトルを定義（方向 × 移動距離）
    private Vector3 movementPerSecond;

    // カメラオブジェクトをSceneから選択して読み込む
    public GameObject Camera;

    // 新しくゲームオブジェクトが移動する先の位置を定義する
    private Vector3 newGameObjectPosition;

    // ゲームオブジェクトがカメラから離れてもいい距離を指定する
    private int MaxDistanceFromCamera = 10;



    void Start()
    {
        latestDirectionChangeTime = 0f;
        calcuateNewMovementVector();
    }


    // 移動する方向を定義するベクトルを作成するメソッド
    void calcuateNewMovementVector()
    {
        //create a random direction vector with the magnitude of 1, later multiply it with the velocity of the enemy
        movementDirection = new Vector3(
            Random.Range(-1.0f, 1.0f),
            Random.Range(-1.0f, 1.0f),
            Random.Range(-1.0f, 1.0f)).normalized;

        // 1秒間に移動する方向/大きさを定義する
        movementPerSecond = movementDirection * characterVelocity;
    }


    void Update()
    {

        // カメラのtransformを作成する
        Transform CameraTransform = Camera.transform;

        // カメラの位置座標をtransformから取得する
        Vector3 CameraPosition = CameraTransform.position;

        // カメラから対象オブジェクトまでの距離を求める
        // distanceは少数型で、距離を表すスカラー
        float distance = Vector3.Distance(transform.position, CameraPosition);

        // offsetは実際の距離を表すベクトル
        Vector3 offset = Camera.transform.position - transform.position;

        // カメラからの距離が一定値を超えたら近づかせる
        // 距離が5m以上になった場合
        if (distance > MaxDistanceFromCamera)
        {

            // 正規化して、移動ベクトルを方向ベクトルとして扱う
            movementDirection = offset.normalized;

            // Enemyオブジェクトの位置座標が0で、地下に行ってしまうことを避ける
            if (gameObject.transform.position.y < 0)
            {
                movementDirection.y = 1.0f;
            }

            // 1秒間に移動する方向/大きさを定義する
            movementPerSecond = movementDirection * characterVelocity;


            // 新しくEnemyオブジェクトが進む先の位置座標
            newGameObjectPosition = new Vector3(

            // 現在の座標(z, y, z)の位置に、1秒後に進む距離と方向を示した移動ベクトルを追加
            transform.position.x + (movementPerSecond.x * Time.deltaTime),
            transform.position.y + (movementPerSecond.y * Time.deltaTime),
            transform.position.z + (movementPerSecond.z * Time.deltaTime));

            // オブジェクトが進む方向にEnemyオブジェクトの向きも揃える
            //transform.LookAt(newGameObjectPosition, Vector3.up);

            // オブジェクトが進む方向にEnemyオブジェクトの向きも揃える
            transform.rotation = Quaternion.RotateTowards(transform.rotation,
                                 Quaternion.LookRotation(newGameObjectPosition - transform.position),120.0f * Time.deltaTime);



            // このスクリプトをアタッチしているゲームオブジェクトの位置を決定
            transform.position = new Vector3(

        　　 // 現在の座標(z, y, z)の位置に、1秒後に進む距離と方向を示した移動ベクトルを追加
            transform.position.x + (movementPerSecond.x * Time.deltaTime),
            transform.position.y + (movementPerSecond.y * Time.deltaTime),
            transform.position.z + (movementPerSecond.z * Time.deltaTime));

        }


        // カメラからの距離が一定値以内であるときのEnemyの移動を定義
        else
        {

            //if the changeTime was reached, calculate a new movement vector
            if (Time.time - latestDirectionChangeTime > directionChangeTime)
            {
                // 直近にEnemyの1秒あたりの移動ベクトルを変更した時刻を更新
                latestDirectionChangeTime = Time.time;

                // 新しくEnemyの動きを再定義する
                calcuateNewMovementVector();
            }


            // Enemyオブジェクトの位置座標が0で、地下に行ってしまうことを避ける
            if (gameObject.transform.position.y < 0)
            {
                movementPerSecond.y = 1.0f;
            }


            // 新しくEnemyオブジェクトが進む先の位置座標
            newGameObjectPosition = new Vector3(

            // 現在の座標(z, y, z)の位置に、1秒後に進む距離と方向を示した移動ベクトルを追加
            transform.position.x + (movementPerSecond.x * Time.deltaTime),
            transform.position.y + (movementPerSecond.y * Time.deltaTime),
            transform.position.z + (movementPerSecond.z * Time.deltaTime));

            // オブジェクトが進む方向にEnemyオブジェクトの向きも揃える
            //transform.LookAt(newGameObjectPosition, Vector3.up);

            // オブジェクトが進む方向にEnemyオブジェクトの向きも揃える
            transform.rotation = Quaternion.RotateTowards(transform.rotation,
                                 Quaternion.LookRotation(newGameObjectPosition - transform.position), 120.0f * Time.deltaTime);


            // transformはこのスクリプトをアタッチしているゲームオブジェクトの自体の位置/姿勢/スケールを格納
            transform.position = new Vector3(

            // 現在の座標(z, y, z)の位置に、1秒後に進む距離と方向を示した移動ベクトルを追加
            transform.position.x + (movementPerSecond.x * Time.deltaTime),
            transform.position.y + (movementPerSecond.y * Time.deltaTime),
            transform.position.z + (movementPerSecond.z * Time.deltaTime));
        }
    }
}
