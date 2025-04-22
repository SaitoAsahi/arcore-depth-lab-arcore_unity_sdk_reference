using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    // HPゲージを定義
    [SerializeField] int enemyBulletHP;

    // Userからのミサイルへの攻撃威力を定義
    [SerializeField] int damageToMissile;


    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    //ColliderオブジェクトのIsTriggerにチェック入れること。
    private void OnTriggerEnter(Collider collider)
    {
        //Enemyタグのオブジェクトに触れると発動
        if (collider.gameObject.tag == "Bullet" || collider.gameObject.tag == "Bomb")
        {

            //ミサイルのHPからダメージを引く
            enemyBulletHP = enemyBulletHP - damageToMissile;


            // ゲームオブジェクトのHPが0以下になった場合
            if (enemyBulletHP <= 0)
            {

                // Enemyオブジェクトを倒したら、スコアを1加算する
                GameObject.Find("ScoreManager").GetComponent<ScoreManager>().BeatEnemy();

                // 対象のゲームオブジェクトをゲーム場面から取り除く
                Destroy(gameObject);

            }
        }
    }

    //被ダメージ処理
    public void ReceveDamage(int damageScore)
    {
        enemyBulletHP -= damageScore;
        Debug.Log("enemyBulletHP:" + enemyBulletHP);
        //オーバーキルでHPが0を飛び越えても対処できるよう、判定を0以下にしておく
        if (enemyBulletHP <= 0)
        {
            //このスクリプトがアタッチされているオブジェクトを消す
            Destroy(gameObject);
        }
    }
}