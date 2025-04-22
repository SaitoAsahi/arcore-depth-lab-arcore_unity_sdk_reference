using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackFromEnemy : MonoBehaviour
{

    /// <summary>
    /// Prefab that is going to be shoot.
    /// </summary>
    public GameObject Projectile;

    private GameObject _root;

    /// <summary>
    /// Offset from where the projectile starts.
    /// </summary>
    public float ForwardOffset = 0.25f;

    /// <summary>
    /// Gravity force that is applied to the motion.
    /// </summary>
    public float Gravity = 10;

    /// <summary>
    /// Initial velocity value.
    /// </summary>
    public float Velocity = 5;

    /// <summary>
    /// List of splat materials.
    /// </summary>
    public List<Material> SplatMaterials;

    /// <summary>
    /// List of particle materials.
    /// </summary>
    public List<Material> ParticleMaterials;

    /// <summary>
    /// List of projectile materials.
    /// </summary>
    public List<Material> ProjectileMaterials;


    // Enemyがミサイルを発射した直近の時刻
    private float latestShootTime;

    // Enemyが次にミサイルを発射するまでに要する時間
    private readonly float ShootTime = 3f;

    // ミサイルを発射するEnemyオブジェクト
    public GameObject Enemy;



    // Start is called before the first frame update
    void Start()
    {
        // 最初のフレームは発射直後として初期設定
        latestShootTime = 0f;
    }


    // Update is called once per frame
    void Update()
    {
        // 時間を指定してEnemyオブジェクトから攻撃する
        //if the changeTime was reached, calculate a new movement vector
        if (Time.time - latestShootTime > ShootTime)
        {
            // 直近にミサイルを発射した時刻を更新
            latestShootTime = Time.time;

            // ミサイルを発射する
            Shoot();
        }

    }


    /// <summary>
    /// Shoot a projectile.
    /// </summary>
    public void Shoot()
    {

        if (_root == null)
        {
            _root = new GameObject("Projectiles");
        }

        // 照準(reticle)までの位置座標
        Vector3 targetPos = transform.position;

        // Enemyオブジェクトの前方先端の位置座標+ミサイルが発射される位置までの距離*正規化ベクトル
        Vector3 projPos = Enemy.transform.position +
                  (Enemy.transform.forward * ForwardOffset);

        // 照準からミサイルの発射場所までの距離スカラ(ベクトルではなく、方向の要素は持たない)
        float distance = Vector3.Distance(targetPos, projPos);

        // ミサイルが目的地まで届くための威力を計算
        Vector3 impulse = CalculateImpulseToDestiny(projPos, Velocity + distance,
                                                    targetPos, Gravity);

        // ミサイルを複製
        GameObject proj = GameObject.Instantiate<GameObject>(Projectile, _root.transform);

        // ArcMotionクラスをコンポーネントとして読み込みインスタンスを生成する
        ArcMotion motion = proj.GetComponent<ArcMotion>();

        // ランダムに使用するマテリアルを選択する
        int index = Random.Range(0, SplatMaterials.Count);

        //motion.ParticleMaterial = ParticleMaterials[index];
        //motion.SplatMaterial = SplatMaterials[index];
        //motion.ProjectileMaterial = ProjectileMaterials[index];

        // インスタンスのInitializeメソッドで初期化をする
        motion.Initialize(projPos, Gravity, transform.position, transform.rotation);

        // Projectileに推進力を付与
        motion.AddImpulse(impulse);
    }


    // 照準まで到達するのに必要な力の大きさを計算
    private Vector3 CalculateImpulseToDestiny(Vector3 proj_pos, float proj_speed,
                    Vector3 target, float gravity)
    {
        Vector3 delta = target - proj_pos;
        Vector3 deltaXZ = new Vector3(delta.x, 0f, delta.z);

        float speedSquared = proj_speed * proj_speed;
        float speedQuartic = proj_speed * proj_speed * proj_speed * proj_speed;
        float y = delta.y;
        float x = deltaXZ.magnitude;
        float gx = gravity * x;

        float root = speedQuartic - (gravity * ((gravity * (x * x)) + ((2 * y) * speedSquared)));
        if (root < 0)
        {
            return Vector3.zero;
        }

        root = Mathf.Sqrt(root);
        Vector3 groundDir = deltaXZ.normalized;
        float lowAng = Mathf.Atan2(speedSquared - root, gx);
        return ((groundDir * Mathf.Cos(lowAng)) * proj_speed) +
                  ((Vector3.up * Mathf.Sin(lowAng)) * proj_speed);
    }


}
