using UnityEngine;
using System.Collections;
using System.Net.Sockets;
using System.Net;
using System.Net.NetworkInformation;
using System.Threading;
using System;
using System.IO;
using System.Text;

//	many elements of this are copied and rewritten from TrackingBridge
//	maybe a seperate udpUtils dll shared between both should be made to refactor this all
public class VR_UdpClient : MonoBehaviour {

	//string xbIp, pcIp;
	UdpClient client;
	//Thread dataThread;
	IPEndPoint endpoint;

	byte[] data;
	float connection = 3;
	[HideInInspector] public bool connected;

	string pcIp;
	int port;
	//	maximum packets to parse from queue per frame
	int maxPackets = 4;

	//	for reuse to reduce garbage
	//VR_Utils.TrackingPose headsetPose, leftControllerPose, rightControllerPose;
	VR_Utils.Input leftInput, rightInput;

	//https://stackoverflow.com/questions/20038943/simple-udp-example-to-send-and-receive-data-from-same-socket
	// Use this for initialization
	void Start(){

		//xbIp = FindEthernet();
		//pcIp = PcIp(xbIp);
		port = 47000;

		client = new UdpClient(port);

		client.Client.Blocking = false;

		endpoint = new IPEndPoint (IPAddress.Any, 0);

		/*dataThread = new Thread (Receive);
		dataThread.IsBackground = true;
		dataThread.Start();*/

		//	test
		/*try{
			IPEndPoint pc = new IPEndPoint(IPAddress.Parse("192.168.50.1"), 47000 );
			byte[] data = {4,7};

			client.Send(data, data.Length, pc);
			Debug.Log("test packet sent!");
		}
		catch (Exception e){
			Debug.Log("UDP send error: " + e.ToString());
		}*/

		InvokeRepeating ("Heartbeat", 3, 3);
	}

	void SendPacket(byte[] packet){
		IPEndPoint pcEP = new IPEndPoint(IPAddress.Parse(pcIp), port);
		client.Send(packet, packet.Length, pcEP);
	}

	void Update(){
		if (client.Available > 0) {
			for (int i = 0; i < Mathf.Clamp(client.Available, 0, maxPackets); i++) {
				try {
					data = client.Receive (ref endpoint);
					if (connection >= 3){
						connected = true;
						Debug.Log("connected!");
						VR_PlayerHandle.OnConnectionChanged(true);
					}
					connection = 0;
					pcIp = endpoint.Address.ToString();	//	caches pcip
					//Debug.Log("Cached ip as: " + pcIp);
					DecodePacket(data);
					//Debug.Log("received packet! " + data.Length + " bytes, from: " + endpoint.Address + ":" + endpoint.Port);
				} catch (SocketException) {
					connection += Time.deltaTime;
				}	
			}
		} else if (connected){
			connection += Time.deltaTime;
		}
		if (connection >= 3 & connected) {
			connected = false;
			Debug.Log("disconnected!");
			VR_PlayerHandle.OnConnectionChanged(false);
		}
	}
		
	void DecodePacket(byte[] packet) 
	{
		using (MemoryStream stream = new MemoryStream(packet))
		using (BinaryReader reader = new BinaryReader(stream)) {

			//  header :3
			//var id = reader.ReadString();
			var idRaw = reader.ReadBytes(3);
			var id = Encoding.ASCII.GetString(idRaw);
			var type = reader.ReadByte();

			if (id != "xvr") {
				Console.WriteLine("invalid packet discarded.");
				return;
			}

			switch ((VR_Utils.PacketType)type) 
			{
			case VR_Utils.PacketType.ack: { HandleAck(); break; }
			case VR_Utils.PacketType.config: { HandleConfig(reader); break; }
			case VR_Utils.PacketType.vrData: { HandleVRData(reader); break; }
			}
			//	untested
			reader.Close();
			stream.Close();
			stream.Dispose();
		}
	}

	private void HandleVRData(BinaryReader reader)
	{
		ReadTrackingPose (reader, ref VR_Tracking.headsetPose);
		ReadTrackingPose (reader, ref VR_Tracking.leftControllerPose);
		ReadTrackingPose (reader, ref VR_Tracking.rightControllerPose);

		ReadInput (reader, ref leftInput);
		ReadInput (reader, ref rightInput);

		VR_PlayerHandle.UpdateHandle();
		//throw new NotImplementedException();
	}

	private void HandleConfig(BinaryReader reader)
	{
		VR_Stereo.SetIpd (reader.ReadSingle ());
		VR_Stereo.SetFov (reader.ReadSingle ());
		VR_LensCorrection.SetCorrection (reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());

		Vector3 viewOffset = new Vector3();
		viewOffset.x = reader.ReadSingle();
		viewOffset.y = reader.ReadSingle();
		viewOffset.z = reader.ReadSingle();

		VR_PlayerHandle.tracking.SetViewOffset (viewOffset);

		SendPacket(CreatePacket(VR_Utils.PacketType.ack));
		//throw new NotImplementedException();
	}

	private void HandleAck()
	{
		SendPacket(CreatePacket(VR_Utils.PacketType.ack));
		//throw new NotImplementedException();
	}

	byte[] CreatePacket(VR_Utils.PacketType type) {
		Debug.Log ("Creating packet: " + type.ToString());
		switch(type)
		{
		case VR_Utils.PacketType.ack : 
			{ 
				return MakeHeader(type);
			}
		case VR_Utils.PacketType.config:
			{
				var header = MakeHeader(type);

				byte[] data;

				using (MemoryStream stream = new MemoryStream())
				using (BinaryWriter writer = new BinaryWriter(stream))
				{
					writer.Write(VR_Stereo.GetIpd());
					writer.Write(VR_Stereo.GetFov());
					writer.Write(VR_LensCorrection.GetCubicDistortion());
					writer.Write(VR_LensCorrection.GetDistortion());
					writer.Write(VR_LensCorrection.GetScale());
					writer.Write(VR_PlayerHandle.tracking.GetViewOffset().x);
					writer.Write(VR_PlayerHandle.tracking.GetViewOffset().y);
					writer.Write(VR_PlayerHandle.tracking.GetViewOffset().z);

					data = stream.ToArray();

					//  untested
					writer.Close();
					stream.Close();
					stream.Dispose();
				}

				byte[] packet = new byte[header.Length + data.Length];

				Buffer.BlockCopy(header, 0, packet, 0, header.Length);
				Buffer.BlockCopy(data, 0, packet, header.Length, data.Length);

				return packet;
			}
		case VR_Utils.PacketType.heartbeat:
			{
				var header = MakeHeader(type);

				byte[] data;

				using (MemoryStream stream = new MemoryStream())
				using (BinaryWriter writer = new BinaryWriter(stream))
				{
					//	frame timing
					writer.Write(Time.unscaledDeltaTime * 1000f);
					//	loadBlackout
					//	TODO
					writer.Write(false);

					data = stream.ToArray();

					//  untested
					writer.Close();
					stream.Close();
					stream.Dispose();
				}

				byte[] packet = new byte[header.Length + data.Length];

				Buffer.BlockCopy(header, 0, packet, 0, header.Length);
				Buffer.BlockCopy(data, 0, packet, header.Length, data.Length);

				return packet;
			}
		}
		return null;
	}

	byte[] MakeHeader(VR_Utils.PacketType type) 
	{
		var header = new byte[4];
		//  id
		byte[] id = Encoding.ASCII.GetBytes("xvr");
		System.Buffer.BlockCopy(id, 0, header, 0, id.Length);

		//  type
		header[3] = Convert.ToByte((int)type);

		return header;
	}

	//	seperate thread
	void Receive(){
		Debug.Log ("receiver thread started"); 
		IPEndPoint ep = new IPEndPoint (IPAddress.Any, 0);
		
		while (true) {
			try{
				//Debug.Log("waiting for packet");
				byte[] data = client.Receive(ref ep);

				//Debug.Log("packet received!");
				//Debug.Log(data.Length + " bytes from: " + ep.Address + " : " + ep.Port);
			}
			catch (Exception e){
				Debug.Log ("UDP error: " + e.Message);
			}
		}
	}

	void Heartbeat()
	{
		if (!connected)
			return;
		SendPacket(CreatePacket(VR_Utils.PacketType.heartbeat));
	}


	static void ReadTrackingPose(BinaryReader reader, ref VR_Utils.TrackingPose pose) 
	{
		pose.position.x = reader.ReadSingle();
		pose.position.y = reader.ReadSingle();
		pose.position.z = reader.ReadSingle();

		pose.rotation.x = reader.ReadSingle();
		pose.rotation.y = reader.ReadSingle();
		pose.rotation.z = reader.ReadSingle();
		pose.rotation.w = reader.ReadSingle();
	}

	static void ReadInput(BinaryReader reader, ref VR_Utils.Input input)
	{
		input.indexTrigger = reader.ReadSingle();
		input.handTrigger = reader.ReadSingle();
		input.thumbstick.x = reader.ReadSingle();
		input.thumbstick.y = reader.ReadSingle();
		input.startButton = reader.ReadSingle();
		input.button1 = reader.ReadSingle();
		input.button2 = reader.ReadSingle();
		input.thumbRest = reader.ReadSingle();
	}

	//	cleanup
	void OnApplicationQuit(){
		client.Close ();
		//dataThread.Abort();
	}
}
