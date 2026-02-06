using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class ClickerGame : MonoBehaviour {
    private int score = 0;
    private int clickPower = 1; 
    private int itemCost = 50;  
    private string apiKey = "/sSp3O+cEf5Bco80+ESi+TmpCwxlZ0ndsywZzuJzumCrOkkZmSgk5ueG7yYws2j8h0RhIvtU3f7AyxOzWuakRg==";

    void OnGUI() {
        GUIStyle s = new GUIStyle(GUI.skin.label);
        s.fontSize = 30; s.normal.textColor = Color.white;
　　　　
　　　　GUI.Label(new Rect(50, 20, 500, 50), "SCORE: " + score, s);
      　GUI.Label(new Rect(50, 60, 500, 50), "POWER: " + clickPower + " / Click", s);

      　 if (GUI.Button(new Rect(50, 120, 250, 100), "CLICK!")) {
            score += clickPower;
        }

        
        GUI.enabled = (score >= itemCost); // お金が足りない時はボタンを押せなくする
        if (GUI.Button(new Rect(50, 250, 250, 80), "BUY ITEM (" + itemCost + "pts)\nPower +5")) {
            score -= itemCost;
            clickPower += 5;
            itemCost = (int)(itemCost * 1.5f); // 次の値段を1.5倍にする（インフレ要素）
        }
        GUI.enabled = true;

       
        if (GUI.Button(new Rect(50, 350, 250, 60), "SEND RANKING")) {
            StartCoroutine(PostScore(score));
        }
    }

    IEnumerator PostScore(int val) {
        WWWForm f = new WWWForm();
        f.AddField("score", val.ToString());
        using (UnityWebRequest w = UnityWebRequest.Post("https://unityroom.com", f)) {
            w.SetRequestHeader("Authorization", "Bearer " + apiKey);
            yield return www.SendWebRequest();
        }
    }
}
