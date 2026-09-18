using UnityEngine;
using System.Collections;
using UnityEditor;
using System.Collections.Generic;

public class LightProbePlacer : EditorWindow {

	public LightProbeGroup group;
	public ProbePlacerPreview preview;

	int boundsX = 25, boundsY = 25, boundsZ = 25, densityX = 10, densityY = 5, densityZ = 10;
	bool proximityCheck;

	[MenuItem("360VR Tools/LightProbePlacer")]
	public static void ShowWindow(){
		EditorWindow.GetWindow(typeof(LightProbePlacer));
	}

	void OnGUI() {
		GUILayout.Label("Places light probes based on grid density");

		//	group property field thing
		ScriptableObject scriptableObj = this;
		SerializedObject serialObj = new SerializedObject (scriptableObj);
		SerializedProperty serialProp = serialObj.FindProperty("group");

		GUILayout.Label("LightProbeGroup:");
		EditorGUILayout.PropertyField (serialProp, true);
		serialObj.ApplyModifiedProperties();

		GUILayout.Space(5);

		//	bounds property fields
		GUILayout.Label("Bounds (x,y,z):");
		boundsX = EditorGUILayout.IntField(boundsX);
		boundsY = EditorGUILayout.IntField(boundsY);
		boundsZ = EditorGUILayout.IntField(boundsZ);
		GUILayout.Space(1);

		GUILayout.Label("Density (x,y,z):");
		densityX = EditorGUILayout.IntField(densityX);
		densityY = EditorGUILayout.IntField(densityY);
		densityZ = EditorGUILayout.IntField(densityZ);

		GUILayout.Label("Check Proximity?");
		proximityCheck = EditorGUILayout.Toggle(proximityCheck);

		GUILayout.Space(5);
		GUILayout.Label("Estimated total: " + GetTotal());

		if (group != null) {
			if (GUILayout.Button ("Setup Preview"))
				SetupPreview();
			if (GUILayout.Button ("Place Probes"))
				PlaceProbes();
			if (GUILayout.Button ("Clear Probes"))
				group.probePositions = null;

			if (preview) {
				ProbePlacerPreview.boundsX = boundsX;
				ProbePlacerPreview.boundsY = boundsY;
				ProbePlacerPreview.boundsZ = boundsZ;

				ProbePlacerPreview.densityX = densityX;
				ProbePlacerPreview.densityY = densityY;
				ProbePlacerPreview.densityZ = densityZ;
			}
		} else if (preview != null) {
			DestroyImmediate(preview);
		}
	}

	void OnDestroy(){
		if (preview != null)
			DestroyImmediate (preview);
	}

	void SetupPreview(){
		if (preview == null)
			preview = group.gameObject.AddComponent<ProbePlacerPreview> ();
		else
			DestroyImmediate (preview);
	}

	int GetTotal(){
		return densityX * densityY * densityZ;
		}

	void PlaceProbes() {

		List<Vector3> positions = new List<Vector3>();
		var total = GetTotal();

		var spacingX = (float)boundsX / (densityX - 1);
		var spacingY = (float)boundsY / (densityY - 1);
		var spacingZ = (float)boundsZ / (densityZ - 1);

		var startPos = group.transform.position - new Vector3(
			boundsX / 2.0f,
			boundsY / 2.0f,
			boundsZ / 2.0f
		);

		for (int y = 0; y < densityY; y++)
		{
			for (int z = 0; z < densityZ; z++)
			{
				for (int x = 0; x < densityX; x++)
				{
					Vector3 cursorPos = startPos;

					cursorPos.x += x * spacingX;
					cursorPos.y += y * spacingY;
					cursorPos.z += z * spacingZ;

					if (proximityCheck) {
						if(Physics.CheckSphere(cursorPos, 3f))
							positions.Add(group.transform.InverseTransformPoint(cursorPos));
					}
					else
						positions.Add(group.transform.InverseTransformPoint(cursorPos));
				}
			}
		}

		group.probePositions = positions.ToArray();
		Debug.Log (positions.Count + " Probes placed!");
		positions.Clear();
		positions = null;
		if(preview != null)
			DestroyImmediate(preview);
	}
}
