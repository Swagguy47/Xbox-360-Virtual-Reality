using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class VR_LensCorrection : MonoBehaviour {

	[SerializeField] RawImage _leftEye, _rightEye;
	static Material leftEye, rightEye;

	void Awake(){
		leftEye = _leftEye.material;
		rightEye = _rightEye.material;
	}

	//	cubicDistortion mostly effects the image edges
	//	distortion effects the whole image
	//	I personally only use cubicDistortion
	public static void SetCorrection(float cubicDistortion, float distortion = 0, float setScale = -1){
		//	this should scale the image to best fit given any distortion, but probably isn't perfect
		float scale;
		if(setScale == -1)
			scale = (1f - (cubicDistortion == 0 ? 0 : cubicDistortion / 10)) - (distortion == 0 ? 0 : distortion / 5);
		else
			scale = setScale;

		leftEye.SetFloat("_cubicDistortion", cubicDistortion);
		leftEye.SetFloat("_distortion", distortion);
		leftEye.SetFloat("_scale", scale);

		rightEye.SetFloat("_cubicDistortion", cubicDistortion);
		rightEye.SetFloat("_distortion", distortion);
		rightEye.SetFloat("_scale", scale);
	}

	public static float GetCubicDistortion(){
		return leftEye.GetFloat ("_cubicDistortion");
	}

	public static float GetDistortion(){
		return leftEye.GetFloat ("_distortion");
	}

	public static float GetScale(){
		return leftEye.GetFloat ("_scale");
	}
}
