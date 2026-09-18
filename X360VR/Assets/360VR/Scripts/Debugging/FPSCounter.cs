using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class FPSCounter : MonoBehaviour {

	//	Don't convert this to GUI so I can attach it to a controller later :)
	TextMesh text;

	const int sampleSize = 25;
	float[] samples = new float[sampleSize];
	int sampleIndex = 0;

	// Use this for initialization
	void Start () {
		text = GetComponent<TextMesh>();
		InvokeRepeating ("UpdateCounter", 0.2f, 0.2f);
	}
	
	// Update is called once per frame
	void Update () {
		float currentFps = 1f / Time.unscaledDeltaTime;

		// frame sample
		samples[sampleIndex++] = currentFps;
		if (sampleIndex >= sampleSize)
			sampleIndex = 0;
	}

	void UpdateCounter(){
		var fps = Mathf.RoundToInt (1f / Time.unscaledDeltaTime);

		text.text = "FPS: " + fps;
		text.text += "\nAvg: " + (Mathf.Round((Time.unscaledDeltaTime * 1000f)* 100f) / 100f) + "ms";
	}
}
