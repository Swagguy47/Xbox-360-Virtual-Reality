using UnityEngine;
using System.Collections;

public class VR_InteractionLaser : MonoBehaviour {

	[SerializeField] Transform targetBone;
	[SerializeField] Animator animator;

	Vector3 targetPosition;
	Quaternion targetRotation
	;
	Vector3 resetPosition = new Vector3 (0, 0, 10);	//	local

	public void SetVisible(bool visible){
		animator.SetBool("visible", visible);
		if (visible) {
			targetPosition = Vector3.zero;
			targetBone.localPosition = resetPosition;
		}
	}

	void LateUpdate(){
		var noTarget = targetPosition == Vector3.zero;
		Vector3 desiredPos = noTarget ? transform.TransformPoint(resetPosition) : targetPosition;
		Quaternion desiredRot = noTarget ? transform.rotation : targetRotation;

		targetBone.position = Vector3.Lerp(targetBone.position, desiredPos, Time.unscaledDeltaTime * 20);
		targetBone.rotation = Quaternion.Slerp (targetBone.rotation, desiredRot, Time.unscaledDeltaTime * 20);
	}

	public void SetTarget(Vector3 position, Quaternion rotation){
		targetPosition = position;
		targetRotation = rotation == Quaternion.identity ? targetRotation : rotation;
	}
}
