using UnityEngine;
using System.Collections;

public class ProbePlacerPreview : MonoBehaviour {

	[HideInInspector] public static int boundsX = 25, boundsY = 25, boundsZ = 25, densityX = 5, densityY = 10, densityZ = 5;

	void OnDrawGizmos(){
		Gizmos.color = new Color(1f, 1f, 0, 0.33f);
		Gizmos.DrawCube (transform.position, new Vector3 (boundsX, boundsY, boundsZ));

		Gizmos.color = Color.white;

		var total = densityX * densityY * densityZ;

		var spacingX = (float)boundsX / (densityX - 1);
		var spacingY = (float)boundsY / (densityY - 1);
		var spacingZ = (float)boundsZ / (densityZ - 1);

		var startPos = transform.position - new Vector3(boundsX / 2.0f, boundsY / 2.0f, boundsZ / 2.0f);
		//Gizmos.DrawIcon (cursorPos, "probe.png", false);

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

					Gizmos.DrawIcon (cursorPos, "probe.png", false);
				}
			}
		}
	}
}
