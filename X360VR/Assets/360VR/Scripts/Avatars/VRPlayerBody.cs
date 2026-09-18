using UnityEngine;
using System.Collections;

public class VRPlayerBody : MonoBehaviour {

	AvatarRigMap avatar;

	void Start () {
		avatar = GetComponent<AvatarRigMap>();
	}
	
	// Update is called once per frame
	void Update () {
		if (!avatar.mapped)
			return;

		avatar.rig.body.neck.localScale = Vector3.zero;
	}
}
