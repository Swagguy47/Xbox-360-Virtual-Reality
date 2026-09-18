using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AvatarRigMap : MonoBehaviour {

	public bool mapped;
	//public List<Transform> bones = new List<Transform>();
	Dictionary<string, Transform> bones = new Dictionary<string, Transform>();
	public AvatarRig rig;

	[HideInInspector] public int incriment = 0;

	#region structs
	[System.Serializable]
	public struct AvatarRig{
		public Body body;
		public Arm leftArm, rightArm;
		public Fingers leftHand, rightHand;
		public Leg leftLeg, rightLeg;
	}

	[System.Serializable]
	public struct Body{
		public Transform root, spine, chest, neck, head;
	}

	[System.Serializable]
	public struct Arm{
		public Transform clav, shoulder, elbow, wrist;
	}

	[System.Serializable]
	public struct Leg{
		public Transform hip, knee, ankle, foot;
	}

	[System.Serializable]
	public struct Fingers{
		public Finger thumb, index, middle, ring, pinky;
	}

	[System.Serializable]
	public struct Finger{
		public Transform a, b, c;
	}
	#endregion

	public void FetchRig()
	{
		Debug.Log ("AvatarRigMap-FetchRig");
		//	force all meshes to UpdateWhenOffscreen to prevent flickering
		SetupMeshes();
		Debug.Log ("AvatarRigMap-SetupMeshes");
		GetBones (transform.GetChild(0));
		Debug.Log("found all bones!");

		rig = new AvatarRig();

		rig.body = MapBody();

		rig.leftArm = MapArm("LF");
		rig.rightArm = MapArm("RT");

		rig.leftHand = MapHand("LF");
		rig.rightHand = MapHand("RT");

		rig.leftLeg = MapLeg("LF");
		rig.rightLeg = MapLeg("RT");

		bones.Clear();
		bones = null;

		mapped = true;
		Debug.Log ("avatar mapped!");
	}

	//	For crash debugging
	public void IncrimentalFetch()
	{
		switch (incriment) {
		case(0) : {
				Debug.Log ("AvatarRigMap-SetupMeshes()");
				//	force all meshes to UpdateWhenOffscreen to prevent flickering
				SetupMeshes();
				break;
			}
		case(1) : {
				Debug.Log ("AvatarRigMap-GetBones()");
				GetBones (transform.GetChild(0));
				break;
			}
		case(2) : {
				Debug.Log ("AvatarRigMap-Creating new AvatarRig");
				rig = new AvatarRig();
				break;
			}
		case(3) : {
				Debug.Log ("AvatarRigMap-MapBody()");
				rig.body = MapBody();
				break;
			}
		case(4) : {
				Debug.Log ("AvatarRigMap-Mapping Both Arms");
				rig.leftArm = MapArm("LF");
				rig.rightArm = MapArm("RT");
				break;
			}
		case(5) : {
				Debug.Log ("AvatarRigMap-Mapping Both Hands");
				rig.leftHand = MapHand("LF");
				rig.rightHand = MapHand("RT");
				break;
			}
		case(6) : {
				Debug.Log ("AvatarRigMap-Mapping Both Legs");
				rig.leftLeg = MapLeg("LF");
				rig.rightLeg = MapLeg("RT");
				break;
			}
		case(7) : {
				Debug.Log ("Mapping complete! mapped=true");
				bones.Clear();
				bones = null;
				mapped = true;
				break;
			}
		default : {
				Debug.Log ("No more actions to iterate");
				break;
			}
		}

		incriment++;
	}

	void SetupMeshes(){
		foreach (Transform child in transform) {
			var mesh = child.gameObject.GetComponent<SkinnedMeshRenderer>();
			if (mesh == null)
				continue;
			mesh.updateWhenOffscreen = true;
		}
	}

	/*void GetBones(Transform root){
		foreach (Transform child in root) {
			bones.Add (child.name, child);
			if(child.childCount > 0)
				GetBones (child);
		}
	}*/

	void GetBones(Transform root){
		for (int i = 0; i < root.childCount; i++) {
			var child = root.GetChild(i);

			bones.Add(child.name, child);
			if(child.childCount > 0)
				GetBones (child);
		}
	}

	Transform FindBone(string name){
		/*foreach (Transform bone in bones)
			if (bone.name.Contains(name + "__Skeleton"))
				return bone;
		return null;*/
		return bones[name + "__Skeleton"];
	}

	//	Hopefully prevents crashes
	/*Transform FindBone(string name, Transform root = null)
	{
		if (root == null)
			root = transform.GetChild(0);
		for (int i = 0; i < root.childCount; i++) {
			var bone = root.GetChild(i);
			if (bone.name.Contains (name + "__Skeleton"))
				return bone;
			else if (bone.childCount > 0)
				return FindBone(name, bone);
		}
		return null;
	}*/

	Fingers MapHand(string side){
		var hand = new Fingers();
		var fingers = "ABCDT"; // plus THUMB

		for(int i = 0; i < 5; i++){
			var id = fingers[i];
			if (id == 'T') {
				var fingerName = side + "_THUMB";
				hand.thumb = MapFinger(fingerName);
			} else {
				var fingerName = side + "_FING" + id;
				var finger = MapFinger(fingerName);

				switch (i) {
				case (0): {hand.index = finger; break;}
				case (1): {hand.middle = finger; break;}
				case (2): {hand.ring = finger; break;}
				case (3): {hand.pinky = finger; break;}
				}
			}
		}

		return hand;
	}

	Finger MapFinger(string name){
		var finger = new Finger();
		finger.a = FindBone(name);
		finger.b = finger.a.GetChild(0);
		finger.c = finger.b.GetChild(0);
		return finger;
	}

	Leg MapLeg(string side){
		var leg = new Leg();
		leg.hip = FindBone(side + "_H");
		leg.knee = leg.hip.GetChild(0);
		leg.ankle = leg.knee.GetChild(0);
		leg.foot = leg.ankle.GetChild(0);
		return leg;
	}

	Arm MapArm(string side){
		var arm = new Arm();
		var joints = "CSEW";

		for (int i = 0; i < 4; i++) {
			var id = joints[i];
			var boneName = side + "_" + id;
			var bone = FindBone(boneName);

			switch (i) {
			case (0): {arm.clav = bone; break;}
			case (1): {arm.shoulder = bone; break;}
			case (2): {arm.elbow = bone; break;}
			case (3): {arm.wrist = bone; break;}
			}
		}
		return arm;
	}

	Body MapBody(){
		var body = new Body();
		body.root = FindBone("BASE");
		body.spine = FindBone("BACKA");
		body.chest = FindBone("BACKB");
		body.neck = FindBone("NECK");
		body.head = FindBone("HEAD");

		return body;
	}
}
