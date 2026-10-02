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
}
