using UnityEngine;
using System.Collections;

public class VR_PlayerHandle : MonoBehaviour {

	[SerializeField] VR_Tracking _tracking;
	//[SerializeField] 
	public static VR_Tracking tracking;

	[SerializeField] TextMesh _statusLabel;
	//[SerializeField] 
	public static TextMesh statusLabel;

	void Awake () {
		tracking = _tracking;
		statusLabel = _statusLabel;
	}

	public static void UpdateHandle()
	{
		tracking.UpdatePoses();
	}

	public static void OnConnectionChanged(bool connected)
	{
		if (connected)
			statusLabel.gameObject.SetActive (false);
		else {
			statusLabel.text = "Disconnected from TrackingBridge";
			statusLabel.gameObject.SetActive (true);
		}
	}
}
