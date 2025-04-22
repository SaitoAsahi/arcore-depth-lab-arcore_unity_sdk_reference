//-----------------------------------------------------------------------
// <copyright file="Projectile.cs" company="Google LLC">
//
// Copyright 2020 Google LLC
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
// http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.
//
// </copyright>
//-----------------------------------------------------------------------

using System.Collections;
using System.Collections.Generic;
using GoogleARCore;
using UnityEngine;

/// <summary>
/// A projected 3D cursor to guide the user in augmented reality.
/// </summary>
public class Projectile : MonoBehaviour
{

    // Rigitbodyシミュレーションをメンバ変数(クラスの変数であるアトリビュート)として宣言
    private Rigidbody _rigidbody;

    // Start is called before the first frame update
    private void Start()
    {
        // ゲームオブジェクトのコンポーネントはクラスのインスタンス
        // コンポーネントインスタンスの参照にはGetComponent関数を使う
        _rigidbody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    private void Update()
    {
        // rigitbodyコンポーネントが静止状態かつ(&&)、物理演算が無効化されていない場合
        if (_rigidbody.IsSleeping() && !_rigidbody.isKinematic)
        {

            // _rigitbodyの物理演算を無効化
            _rigidbody.isKinematic = true;

            // CreateAnchor関数を実行
            CreateAnchor();
        }

    }

    // アンカーを作成する関数
    private void CreateAnchor()
    {

        Vector3 screenPoint = Camera.main.WorldToScreenPoint(transform.position);

        // Raycasts against the location the object stopped.
        TrackableHit hit;


        // raycastのhit分類を表すインスタンス;raycastFilterを定義
        TrackableHitFlags raycastFilter = TrackableHitFlags.PlaneWithinPolygon |
            TrackableHitFlags.FeaturePointWithSurfaceNormal;

        // Frame.Raycast：ARcoreで検出された物体にRayCastを実行し、hitしたらtrueを返す
        // raycastがヒットした場合の処理を記述
        if (Frame.Raycast(screenPoint.x, screenPoint.y, raycastFilter, out hit))
        {

            // Uses hit pose and camera pose to check if hittest is from the
            // back of the plane, if it is, no need to create the anchor.
            // RayCastが当たったのが、ARCoreで検出済みの平面だった場合、Ankerを作らない
            if ((hit.Trackable is DetectedPlane) &&
                Vector3.Dot(Camera.main.transform.position - hit.Pose.position,
                    hit.Pose.rotation * Vector3.up) < 0)
            {
                // 検出済みの平面にraycastが当たったと通知(新しいAnkerは作る必要がない)
                Debug.Log("Hit at back of the current DetectedPlane");
            }
            else
            {
                // Creats an anchor to allow ARCore to track the hitpoint as understanding of
                // the physical world evolves.
                var anchor = hit.Trackable.CreateAnchor(hit.Pose);
                transform.SetParent(anchor.transform, true);
            }
        }
    }

    // "Enemy"タグの付いたゲームオブジェクトにProjectileが衝突した場合の処理を実行する関数
    // Updateに書き込まなくても、OnCollisionEnterはイベントドリブンで実行される組み込み関数
    void OnCollisionEnter(Collision collision)
    {

        // Enemyタグが付いたゲームオブジェクトに衝突した場合
        if (collision.gameObject.name == "Enemy"){

            // 対象のゲームオブジェクトをゲーム場面から取り除く
            Destroy(gameObject);
        }

        // 衝突した対象がEnemyタグオブジェクトではない場合
        else
        {
            //それ以外の処理：何も実行せずにこの関数を終了
            return;
        }
    }
}
