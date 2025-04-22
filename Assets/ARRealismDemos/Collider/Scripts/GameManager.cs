using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{


	GameObject gameOver;

	GameObject gameClear;

	GameObject attacked;



	// GameOver状態を表すbool値フラグ
	private bool isGameOver = false;

	// GameClear状態を表すbool値フラグ
	private bool isGameClear = false;

	// ダメージを受けている状態を表すboolフラグ
	private bool isAttacked = false;


	// Start is called before the first frame update
	void Start()
	{

		//シーンを切り替えてもこのゲームオブジェクトを削除しないようにする
		DontDestroyOnLoad(gameObject);

		// アトリビュートとして"GameOverText"と名前が付いたGameObjectを指定する
		//this.gameOver = GameObject.Find("GameOverText");
		this.gameOver = GameObject.Find("GameOverBackground");

		// GameOverするまでは「GameOver」テキストを表示しない
		this.gameOver.SetActive(false);

		//this.gameClear = GameObject.Find("GameClearText");
		this.gameClear = GameObject.Find("GameClearBackground");

		// GameOverするまでは「GameClear」テキストを表示しない
		this.gameClear.SetActive(false);


		// アトリビュートとして"GameClearText"と名前が付いたGameObjectを指定する
		//this.attacked = GameObject.Find("DamageBoard");

		// 攻撃を受けるまではこのゲームオブジェクトを表示しない
		//this.attacked.SetActive(false);



	}

	// GameOverテキストの表示(アクティブ/非アクティブ)を管理する関数
	public void GameOver()
	{
		// GameOverテキストの表示を有効化する
		this.gameOver.SetActive(true);

		// GameOver状態を表すbool値フラグを"true"に設定する
		this.isGameOver = true;
	}


	// GameClearテキストの表示(アクティブ/非アクティブ)を管理する関数
	public void GameClear()
	{
		// GameClearテキストの表示を有効化する
		this.gameClear.SetActive(true);

		// GameOver状態を表すbool値フラグを"true"に設定する
		this.isGameClear = true;
	}


	// 攻撃を受けている状態の表示を管理する関数
	public void Attacked()
    {
		// 攻撃を受けている状態を示す表示を有効化する
		this.attacked.SetActive(true);

		// 攻撃を受けている状態を示すbool値フラグを"true"に設定する
		this.isAttacked = true;
	}



	// Update is called once per frame
	void Update()
    {

		// ゲームをクリアしたら最初の画面に移動
		if (isGameClear==true)
        {

			// 3秒後にスタート画面へ遷移
			Invoke("back2start", 3);

			// 再度ゲームをスタートする時にゲームクリアのままにならないにゲームステートを元に戻す
			isGameClear = false;

		}


		// ゲームオーバーになったら最初の画面に移動
        if (isGameOver==true)
        {

			// 3秒後にスタート画面へ遷移
			Invoke("back2start", 3);

			// 再度ゲームをスタートする時にゲームオーバーのままにならないようにゲームステートを元に戻す
			isGameOver = false;

		}


	}

	// スタート画面へ戻る
	public void back2start()
    {
		// GameSceneをロード
		SceneManager.LoadScene("Opening");
	}


	
}
