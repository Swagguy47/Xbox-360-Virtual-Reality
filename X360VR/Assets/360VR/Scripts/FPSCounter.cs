using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class FPSCounter : MonoBehaviour {

	TextMesh text;

	const int sampleSize = 25;
	float[] samples = new float[sampleSize];
	int sampleIndex = 0;

	float avgFps = 0;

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
		float sum = 0;
		var count = 0;

		for (int i = 0; i < samples.Length; i++) {
			if (samples [i] > 0) {
				sum += samples [i];
				count++;
			}

			avgFps = count > 0 ? sum / count : 0f;
			var fps = Mathf.RoundToInt (1f / Time.unscaledDeltaTime);

			text.text = "FPS: " + fps;
			text.text += "\nAvg: " + (((Time.unscaledDeltaTime * 1000f) * 10000000) / 10000000) + "ms";
		}
	}
}
