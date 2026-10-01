using UnityEngine;
using System.Collections;
using System.Net.Sockets;
using System.Net;
using System.Net.NetworkInformation;
using System.Threading;
using System;

public class VR_UdpClient : MonoBehaviour {

	//string xbIp, pcIp;
	UdpClient client;
	Thread dataThread;
	IPEndPoint endpoint;

	//https://stackoverflow.com/questions/20038943/simple-udp-example-to-send-and-receive-data-from-same-socket
	// Use this for initialization
	void Start(){

		//xbIp = FindEthernet();
		//pcIp = PcIp(xbIp);

		client = new UdpClient(47000);

		client.Client.Blocking = false;

		endpoint = new IPEndPoint (IPAddress.Any, 0);

		/*dataThread = new Thread (Receive);
		dataThread.IsBackground = true;
		dataThread.Start();*/

		//	test
		try{
			IPEndPoint pc = new IPEndPoint(IPAddress.Parse("192.168.50.1"), 47000 );
			byte[] data = {4,7};

			client.Send(data, data.Length, pc);
			Debug.Log("test packet sent!");
		}
		catch (Exception e){
			Debug.Log("UDP send error: " + e.ToString());
		}
	}

	void Update(){
		if (client.Available > 0) {
			try{
				byte[] data = client.Receive(ref endpoint);
				Debug.Log("received packet! " + data.Length + " bytes, from: " + endpoint.Address + ":" + endpoint.Port);
			}
			catch(SocketException){
			}
		}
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
		dataThread.Abort();
	}
}
