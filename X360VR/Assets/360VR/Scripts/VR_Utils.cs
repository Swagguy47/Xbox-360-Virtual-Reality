using UnityEngine;
using System.Collections;

public class VR_Utils : MonoBehaviour {

	public enum PacketType
	{
		ack = 0,
		heartbeat = 1,
		config = 2,
		vrData = 3
	};

	public struct TrackingPose 
	{
		public Vector3 position;
		public Quaternion rotation;
	};

	public struct Input 
	{
		public float indexTrigger;
		public float handTrigger;
		public Vector2 thumbstick;
		public float startButton;
		public float button1;
		public float button2;
		public float thumbRest;
	}
}
