using UnityEngine;
using System.Collections;

public class VR_InteractionLaser : MonoBehaviour {

	[SerializeField] Transform targetBone;
	[SerializeField] Animator animator;

	Vector3 targetPosition;
	Quaternion targetRotation;
	Vector3 resetPosition = new Vector3 (0, 0, 6);	//	local

	bool isVisible;

	public void SetVisible(bool visible){
		animator.SetBool("visible", visible);
		isVisible = visible;
		if (visible) {
			targetPosition = Vector3.zero;
			targetBone.localPosition = resetPosition;
		}
	}

	void LateUpdate(){
		if (!isVisible)
			return;
		
		var noTarget = targetPosition == Vector3.zero;
		var resetRot = transform.rotation * Quaternion.Euler(0, 180, 0);

		//	cursor
		//targetBone.GetChild(0).gameObject.SetActive(!noTarget);

		Vector3 desiredPos = noTarget ? transform.TransformPoint(resetPosition) : targetPosition;
		Quaternion desiredRot = noTarget ? resetRot : targetRotation;

		targetBone.position = Vector3.Lerp(targetBone.position, desiredPos, Time.unscaledDeltaTime * 20);
		targetBone.rotation = Quaternion.Slerp(targetBone.rotation, desiredRot, Time.unscaledDeltaTime * 20);
	}

	public void SetTarget(Vector3 position, Quaternion rotation){
		targetPosition = position;
		targetRotation = rotation == Quaternion.identity ? targetRotation : rotation;
	}
}
