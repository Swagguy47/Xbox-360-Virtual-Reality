using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace TrackingBridge
{
    internal class UdpServer
    {
        static Thread sendThread, receiveThread;
        static UdpClient server;
        static Timer timer;
        public static Utils.ServerState serverState = Utils.ServerState.disconnected;

        static int pingWait = 0;    //  HACK: should probably be a different timer

        //  https://stackoverflow.com/questions/20038943/simple-udp-example-to-send-and-receive-data-from-same-socket
        public static void Init(int port) 
        {
            //var endpoint = new IPEndPoint(port);
            server = new(port);//new(ip, port);

            //Console.WriteLine($"using port: {port}");
            Utils.port = port;

            /*sendThread = new(ThreadSend);
            sendThread.IsBackground = true;
            sendThread.Start();*/

            receiveThread = new(ThreadReceive);
            receiveThread.IsBackground = true;
            receiveThread.Start();

            //  sets tick rate like InvokeRepeating
            timer = new(ServerTick, null, 0, 8);

            while (true) { }
        }

        //  updates every 8ms
        static void ServerTick(object state) 
        {
            switch (serverState) {
                case Utils.ServerState.disconnected: {
                        ChangeState(Utils.ServerState.awaitPing);
                        Console.WriteLine("Listening for console");
                        break;
                    }
                case Utils.ServerState.awaitPing:
                    {
                        //  prevents spamming ping and potentially overflowing responses into configHandshake
                        if (pingWait > 0)
                            pingWait--;
                        else {
                            pingWait = 120;
                            SendPacket(CreatePacket(Utils.PacketType.ack));
                            Console.Write(".");
                        }
                        break;
                    }
                case Utils.ServerState.trackingUpdates:
                    {
                        
                        break;
                    }
            }

            //UI.ShowServerUI();
        }

        static void SendPacket(byte[] packet) 
        {
            foreach (byte b in packet) {
                //Console.WriteLine(b);
            }
            IPEndPoint xboxEP = new IPEndPoint(IPAddress.Parse(Utils.xbIp), Utils.port);
            server.Send(packet, packet.Length, xboxEP);
        }

        //  updates the moment data is received
        static void ThreadReceive()
        {
            var remoteEP = new IPEndPoint(IPAddress.Any, 0);
            while (true) {
                var data = server.Receive(ref remoteEP); // receiving data
                DecodePacket(data);
                //Console.Write("receive data from " + remoteEP.ToString() + " length: " + data.Length);
            }
        }

        //  TODO
        static byte[] CreatePacket(Utils.PacketType type) {
            switch(type)
            {
                case Utils.PacketType.ack : 
                { 
                        return MakeHeader(type);
                }
                case Utils.PacketType.config:
                    {
                        return MakeHeader(type);
                    }
            }
            return null;
        }

        //  maybe rewrite to use writers?
        static byte[] MakeHeader(Utils.PacketType type) 
        {
            var header = new byte[7];
            //  id
            byte[] id = Encoding.ASCII.GetBytes("x360vr");
            System.Buffer.BlockCopy(id, 0, header, 0, id.Length);

            //  type
            header[6] = Convert.ToByte((int)type);
            
            return header;
        }

        static void DecodePacket(byte[] packet) 
        {
            using (MemoryStream stream = new MemoryStream(packet))
            using (BinaryReader reader = new BinaryReader(stream)) {

                //  header :3
                //var id = reader.ReadString();
                var idRaw = reader.ReadBytes(6);
                var id = Encoding.ASCII.GetString(idRaw);
                var type = reader.ReadByte();

                if (id != "x360vr") {
                    Console.WriteLine("invalid packet discarded.");
                    return;
                }

                switch ((Utils.PacketType)type) 
                {
                    case Utils.PacketType.ack: { HandleAck(reader); break; }
                    case Utils.PacketType.config: { HandleConfig(reader); break; }
                    case Utils.PacketType.heartbeat: { HandleHeartbeat(reader); break; }
                }
            }
        }

        private static void HandleHeartbeat(BinaryReader reader)
        {
            throw new NotImplementedException();
        }

        private static void HandleConfig(BinaryReader reader)
        {
            SendPacket(CreatePacket(Utils.PacketType.ack));
            throw new NotImplementedException();
        }

        private static void HandleAck(BinaryReader reader)
        {
            if (serverState == Utils.ServerState.awaitPing)
            {
                ChangeState(Utils.ServerState.configHandshake);
                SendPacket(CreatePacket(Utils.PacketType.config));
            }
            else if (serverState == Utils.ServerState.configHandshake)
            {
                ChangeState(Utils.ServerState.trackingUpdates);
                Console.WriteLine("Everything's ready!");
            }
            /*else { 
                CreatePacket(Utils.PacketType.ack);
                Console.WriteLine("Responded to console ping");
            }*/
            //throw new NotImplementedException();
        }

        static void ChangeState(Utils.ServerState state) 
        {
            serverState = state;
            Console.WriteLine($"ServerState changed to: {state.ToString()}");
        }
    }
}
