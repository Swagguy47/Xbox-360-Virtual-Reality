using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class DebugConsole : MonoBehaviour {

	TextMesh log;

	void Awake()
	{
		log = GetComponent<TextMesh>();
		Application.logMessageReceived += ParseUnityLog;
	}

	//  ------------------------------------
	//  Intercepting Unity Logs

	void ParseUnityLog(string condition, string stackTrace, LogType type)
	{
		/*foreach (Transform child in transform)
			Destroy (child.gameObject);*/
		//Text label = (Text)GameObject.Instantiate (log, transform);
		log.color = GetLogColor(type);
		log.text = (condition); 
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
