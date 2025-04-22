
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerTracking : MonoBehaviour
{

    //GameObject Player;

    [SerializeField] float Speed;

    // カメラオブジェクトをSceneから選択して読み込む
    public GameObject User;



    // Use this for initialization
    void Start()
    {
        User = GameObject.Find("First Person Camera");
    }

    // Update is called once per frame
    void Update()
    {

        // 飛んでいく方向を向かせる
        gameObject.transform.LookAt(User.transform, Vector3.up);

        // ユーザに向けてロケットを発射
        //transform.position = Vector3.MoveTowards(transform.position, User.transform.position, Speed * Time.deltaTime);
        transform.position = Vector3.MoveTowards(transform.position, User.transform.position, Speed);

    }

    //衝突判定
    void OnTriggerEnter(Collider other)
    {

        //衝突したオブジェクトのタグがPlayerだった場合
        if (other.tag == "MainCamera")
        {
            //このスクリプトがアタッチされているオブジェクト(自分自身)を消す。
            Destroy(gameObject);
        }
    }
}