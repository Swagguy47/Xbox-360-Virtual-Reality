using UnityEngine;
using System.Collections;

public class AvatarMapTest : MonoBehaviour {

	AvatarRigMap avatar;

	//WaitForSeconds wait = new WaitForSeconds(0.5f);

	// Use this for initialization
	void Start () {
		avatar = GetComponent<AvatarRigMap>();
		#if UNITY_EDITOR
		avatar.FetchRig ();
		#endif
	}

	/*void Update(){
		if (Input.GetButtonDown ("Fire1"))
			StartCoroutine_Auto(LogWait());
	}

	IEnumerator LogWait(){
		Debug.Log("incrimentLevel: " + avatar.incriment);
		yield return wait;
		avatar.IncrimentalFetch();
	}*/
}
