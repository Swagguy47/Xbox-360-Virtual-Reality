using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class TestJoysticks : MonoBehaviour {

	// Use this for initialization
	void Start () {
		var label = GetComponent<TextMesh>();

		var joysticks = Input.GetJoystickNames();

		label.text = "";
		foreach (string joystick in joysticks)
			label.text += "\n> " + joystick;
	}

}
