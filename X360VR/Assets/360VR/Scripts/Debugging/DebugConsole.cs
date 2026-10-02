using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class DebugConsole : MonoBehaviour {

	[SerializeField] TextMesh fallbackText;
	string[] logs = {"", "", "", "", ""};
	string combinedLogs = "";

	Rect rect = new Rect(0, 0, 1000, 1080);
	Color logColor = Color.white;

	void Awake()
	{
		Application.logMessageReceived += ParseUnityLog;
	}

	//  ------------------------------------
	//  Intercepting Unity Logs

	void ParseUnityLog(string condition, string stackTrace, LogType type)
	{
		if (logs [0] ==  ">" + condition || logs[0] == ">" + condition + " [multiple]")
			logs [0] = ">" + condition + " [multiple]";
		else {
			logs[4] = logs[3];
			logs[3] = logs [2];
			logs[2] = logs [1];
			logs[1] = logs [0];
			logs[0] = ">" + condition;
		}

		logColor = GetLogColor(type);

		combinedLogs = "";
		for(int i = 0; i < logs.Length; i++) {
			if (i == 0)
				combinedLogs = "";
			else if(logs[i] != string.Empty)
				combinedLogs += "\n";
			combinedLogs += logs[i];
		}

		if (fallbackText != null) {
			fallbackText.text = combinedLogs;
			fallbackText.color = logColor;
		}
	}

	void OnGUI(){
		GUI.color = logColor;
		GUI.skin.label.fontSize = 30;
		GUI.skin.label.fontStyle = FontStyle.Bold;
		GUI.Label(rect, combinedLogs);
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
