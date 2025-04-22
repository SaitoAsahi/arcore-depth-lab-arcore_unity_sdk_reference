
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class PanelManager : MonoBehaviour
{

	[SerializeField] GameObject GOPanel;

 // スタート時にパネルを非表示
public void Start()
    {
		Playgame();        
    }

 // パネルを表示する
public void Stopgame(){
		GOPanel.SetActive(true);
}

 // パネルを非表示
public void Playgame(){
		GOPanel.SetActive(false);
}

}
