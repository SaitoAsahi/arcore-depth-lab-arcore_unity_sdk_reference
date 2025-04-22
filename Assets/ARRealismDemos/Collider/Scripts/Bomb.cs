using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Bomb : MonoBehaviour
{
    public float power;
    public float radius;

    // Update is called once per frame
    void Update()
    {
    }

    // ゲームシーンで衝突判定があった場合に呼び出す
    private void OnTriggerEnter(Collider collider)
    //private void OnCollisionEnter(Collision collision)
    {

        // このスクリプトをアタッチしたオブジェクトが他の"Enemy"オブジェクトに衝突した場合
        if (collider.gameObject.tag == "Enemy")
        //if (collision.gameObject.tag == "Enemy")
        {

            //Explode();

            
            // このスクリプトがアタッチされたオブジェクトの現在地で爆発
            Vector3 explosionPos = transform.position;

            // 爆発のエフェクトを選択
            var ex = GameObject.Find("BigExplosion");

            // 爆発地点の座標を取得
            ex.transform.position = explosionPos;

            // ParticleSystemコンポーネント(クラス)のPlayメソッドを実行
            // ParticleSystemの再生
            ex.GetComponent<ParticleSystem>().Play();

            // 接触した全てのColliderの配列を "colliders"変数として取得
            Collider[] colliders = Physics.OverlapSphere(explosionPos, radius);

            
            // collidersリストの中の要素数分、繰り返し処理を行う
            foreach (Collider hit in colliders)
            {

                // rbをRigitbodyクラスのインスタンスとして宣言
                Rigidbody rb = hit.GetComponent<Rigidbody>();

                // rbインスタンスが空でない場合(Rigitbodyコンポーネントがゲームオブジェクトについている場合)
                if (rb != null)

                    //　RigitbodyクラスのAddExplosionForceメソッドを実行して、爆発効果を表示する
                    rb.AddExplosionForce(power, explosionPos, radius, 3.0F);
                   
            }

            Destroy(gameObject, 1.0f);

            /*
            // Invokeメソッドを使うために定義したメソッド
            void wait2pause()
            {
                // PerticleSystemの停止
                ex.GetComponent<ParticleSystem>().Stop();

            }

            // 3秒後にスタート画面へ遷移
            Invoke("wait2pause", 2);
            */


            // PerticleSystemの停止
            //ex.GetComponent<ParticleSystem>().Stop();

            // 爆弾が爆発したら爆発した爆弾オブジェクトを削除する(2秒後に削除と設定)
            // gameObjectでアタッチしたオブジェクトを示す
            //Destroy(gameObject);

            // PerticleSystemの停止
            //ex.GetComponent<ParticleSystem>().Stop();
            //ex.GetComponent<ParticleSystem>().Pause();

        }

    }

    private void Explode()
    {

        //var exp = GetComponent<ParticleSystem>();

        // 爆発のエフェクトを選択
        var exp = GameObject.Find("BigExplosion");

        exp.GetComponent<ParticleSystem>().Play();

        //exp.Play();

        Destroy(gameObject, 1.0f);

    }



}
