using UnityEngine;
using System.Collections;
using System.Net.Sockets;
using System.Net;
using System.Net.NetworkInformation;
using System.Threading;
using System;
using System.IO;
using System.Text;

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
	}

	void SendPacket(byte[] packet){
		IPEndPoint pcEP = new IPEndPoint(IPAddress.Parse(pcIp), port);
		client.Send(packet, packet.Length, pcEP);
	}

	void Update(){
		if (client.Available > 0) {
			try {
				data = client.Receive (ref endpoint);
				if (connection >= 3){
					connected = true;
					Debug.Log ("connected!");
				}
				connection = 0;
				pcIp = endpoint.Address.ToString();	//	caches pcip
				Debug.Log("Cached ip as: " + pcIp);
				DecodePacket(data);
				//Debug.Log("received packet! " + data.Length + " bytes, from: " + endpoint.Address + ":" + endpoint.Port);
			} catch (SocketException) {
				connection += Time.deltaTime;
			}
		} else if (connected){
			connection += Time.deltaTime;
		}
		if (connection >= 3 & connected) {
			connected = false;
			Debug.Log("disconnected!");
		}
	}

	//	copied from TrackingBridge
	//	should this be a seperate dll shared between both?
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

			Debug.Log("Received packet: " + (VR_Utils.PacketType)type);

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
		throw new NotImplementedException();
	}

	private void HandleConfig(BinaryReader reader)
	{
		SendPacket(CreatePacket(VR_Utils.PacketType.ack));
		throw new NotImplementedException();
	}

	private void HandleAck()
	{
		SendPacket(CreatePacket(VR_Utils.PacketType.ack));
		Console.WriteLine("Responded to pc ping");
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
				return MakeHeader(type);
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

	//	cleanup
	void OnApplicationQuit(){
		client.Close ();
		//dataThread.Abort();
	}
}
