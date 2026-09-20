using UnityEngine;
using System.Collections;

public class VR_Stereo : MonoBehaviour {

	[SerializeField] Camera _leftEye, _rightEye;
	static Camera leftEye, rightEye;

	void Awake(){
		leftEye = _leftEye;
		rightEye = _rightEye;
	}

	//	expects whole ipd, ex: 64
	public static void SetIpd(float ipd){
		var correctedIpd = ipd / 1000;
		var offset = Vector3.right * (correctedIpd / 2);

		leftEye.transform.localPosition = -offset;
		rightEye.transform.localPosition = offset;
	}

	//	will require manual refining
	public static void SetFov(float fov){
		leftEye.fieldOfView = fov;
		rightEye.fieldOfView = fov;
	}

	public static float GetIpd(){
		var fullIpd = rightEye.transform.localPosition.x * 2000;
		return fullIpd;
	}

	public static float GetFov(){
		return leftEye.fieldOfView;
	}
}
