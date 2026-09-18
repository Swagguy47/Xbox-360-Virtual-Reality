using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class DebugConsole : MonoBehaviour {

	TextMesh label;

	string[] logs = {"", "", "", "", ""};

	void Awake()
	{
		label = GetComponent<TextMesh>();
		Application.logMessageReceived += ParseUnityLog;
	}

	//  ------------------------------------
	//  Intercepting Unity Logs

	void ParseUnityLog(string condition, string stackTrace, LogType type)
	{
		/*foreach (Transform child in transform)
			Destroy (child.gameObject);*/
		//Text label = (Text)GameObject.Instantiate (log, transform);
		if (logs [0].Contains (condition))
			logs [0] = ">" + condition + " [multiple]";
		else {
			logs[4] = logs[3];
			logs[3] = logs [2];
			logs[2] = logs [1];
			logs[1] = logs [0];
			logs[0] = condition;
		}

		label.color = GetLogColor(type);
		label.text = "";
		for(int i = 0; i < logs.Length; i++) {
			if (i == 0)
				label.text = ">";
			else if(logs[i] != string.Empty)
				label.text += "\n>";
			label.text += logs[i];
		}
	}

	public static Color GetLogColor(LogType type)
	{
		Color color = Color.white;

		switch (type)
		{
		case LogType.Log: color = Color.white; break;
		case LogType.Warning: color = Color.yellow; break;
		case LogType.Error: color = Color.red; break;
		case LogType.Exception: color = Color.magenta; break;
		case LogType.Assert: color = Color.cyan; break;
		}

		return color;
	}
	//  ------------------------------------
}
