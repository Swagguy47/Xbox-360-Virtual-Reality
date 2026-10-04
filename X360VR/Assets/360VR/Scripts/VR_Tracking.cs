using UnityEngine;
using System.Collections;

public class VR_Tracking : MonoBehaviour {

	[SerializeField] Transform headset, leftController, rightController;
	[HideInInspector] public static VR_Utils.TrackingPose headsetPose, leftControllerPose, rightControllerPose;

	public void UpdatePoses(){
		ChangePose (headset, headsetPose.position, headsetPose.rotation);
		ChangePose (leftController, leftControllerPose.position, leftControllerPose.rotation);
		ChangePose (rightController, rightControllerPose.position, rightControllerPose.rotation);
	}

	public void SetViewOffset(Vector3 offset){
		var viewPoint = headset.GetChild(0).transform;
		viewPoint.localPosition = offset;
	}

	public Vector3 GetViewOffset(){
		var viewPoint = headset.GetChild(0).transform;
		return viewPoint.localPosition;
	}

	void ChangePose(Transform device, Vector3 pos, Quaternion rot)
	{
		device.localPosition = pos;
		device.localRotation = rot;
	}
}
