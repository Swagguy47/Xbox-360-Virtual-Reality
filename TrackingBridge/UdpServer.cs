using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

//  I want to prioritize byte array operations over binarywriter streams in packets that are important to runtime performance
//  to reduce any potential overhead or latency. I believe binarywriter introduces extra data to packets than is technically nessicary
//  which could bog down the x360 when decoding, especially since VR_UdpClient now receives on main thread. Although differences could
//  be very minimal if actually benchmarked.

namespace TrackingBridge
{
    internal class UdpServer
    {
        static Thread sendThread, receiveThread;
        static UdpClient server;
        static Timer timer;
        public static Utils.ServerState serverState = Utils.ServerState.disconnected;

        static int pingWait = 0;    //  HACK: should probably be a different timer
        static int heartbeatLifetime = 0;

        //  https://stackoverflow.com/questions/20038943/simple-udp-example-to-send-and-receive-data-from-same-socket
        public static void Init(int port) 
        {
            Console.WriteLine("(You can start the demo now, if you haven't already)\n");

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
                        Console.WriteLine($"Listening for console (port: {Utils.port})");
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
                        SendPacket(CreatePacket(Utils.PacketType.vrData));
                        break;
                    }
            }

            if (heartbeatLifetime >= 750) {
                Console.WriteLine("x360vr is not responding, restarting connection.");
                ChangeState(Utils.ServerState.disconnected);
                heartbeatLifetime = 0;
            }

            if(serverState == Utils.ServerState.trackingUpdates)
                heartbeatLifetime++;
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
                        //  HACK: this probably garbage heavy
                        var header = MakeHeader(type);

                        byte[] data;

                        using (MemoryStream stream = new MemoryStream())
                        using (BinaryWriter writer = new BinaryWriter(stream))
                        {
                            writer.Write(Config.ipd);
                            writer.Write(Config.fov);
                            writer.Write(Config.cubicDistortion);
                            writer.Write(Config.distortion);
                            writer.Write(Config.scale);
                            writer.Write(Config.viewOffset.X);
                            writer.Write(Config.viewOffset.Y);
                            writer.Write(Config.viewOffset.Z);

                            data = stream.ToArray();

                            //  untested
                            writer.Close();
                            writer.Dispose();
                            stream.Close();
                            stream.Dispose();
                        }

                        byte[] packet = new byte[header.Length + data.Length];

                        Buffer.BlockCopy(header, 0, packet, 0, header.Length);
                        Buffer.BlockCopy(data, 0, packet, header.Length, data.Length);

                        return packet;
                    }
                case Utils.PacketType.vrData:
                    {
                        //  HACK: this probably garbage heavy
                        var header = MakeHeader(type);
                        /*var headsetPose = VR.GetTrackingPose(Utils.DeviceType.headset);
                        var leftControlPose = VR.GetTrackingPose(Utils.DeviceType.leftController);
                        var rightControlPose = VR.GetTrackingPose(Utils.DeviceType.rightController);
                        var leftInput = VR.GetInput(Utils.DeviceType.leftController);
                        var rightInput = VR.GetInput(Utils.DeviceType.rightController);*/

                        byte[] data;

                        using (MemoryStream stream = new MemoryStream())
                        using (BinaryWriter writer = new BinaryWriter(stream))
                        {
                            WriteTrackingPose(writer, VR.GetTrackingPose(Utils.DeviceType.headset));
                            WriteTrackingPose(writer, VR.GetTrackingPose(Utils.DeviceType.leftController));
                            WriteTrackingPose(writer, VR.GetTrackingPose(Utils.DeviceType.rightController));
                            
                            WriteInput(writer, VR.GetInput(Utils.DeviceType.leftController));
                            WriteInput(writer, VR.GetInput(Utils.DeviceType.rightController));

                            data = stream.ToArray();

                            //  untested
                            writer.Close();
                            writer.Dispose();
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

        //  maybe rewrite to use writers?
        static byte[] MakeHeader(Utils.PacketType type) 
        {
            var header = new byte[4];
            //  id
            byte[] id = Encoding.ASCII.GetBytes("xvr");
            System.Buffer.BlockCopy(id, 0, header, 0, id.Length);

            //  type
            header[3] = Convert.ToByte((int)type);
            
            return header;
        }

        static void WriteTrackingPose(BinaryWriter writer, Utils.TrackingPose pose) 
        {
            writer.Write(pose.position.X);
            writer.Write(pose.position.Y);
            writer.Write(pose.position.Z);

            writer.Write(pose.rotation.X);
            writer.Write(pose.rotation.Y);
            writer.Write(pose.rotation.Z);
            writer.Write(pose.rotation.W);
        }

        static void WriteInput(BinaryWriter writer, Utils.Input input)
        {
            writer.Write(input.indexTrigger);
            writer.Write(input.handTrigger);
            writer.Write(input.thumbstick.X);
            writer.Write(input.thumbstick.Y);
            writer.Write(input.startButton);
            writer.Write(input.button1);
            writer.Write(input.button2);
            writer.Write(input.thumbRest);
        }

        static void DecodePacket(byte[] packet) 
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

                switch ((Utils.PacketType)type) 
                {
                    case Utils.PacketType.ack: { HandleAck(); break; }
                    case Utils.PacketType.config: { HandleConfig(reader); break; }
                    case Utils.PacketType.heartbeat: { HandleHeartbeat(reader); break; }
                }

                //  untested
                reader.Close();
                reader.Dispose();
                stream.Close();
                stream.Dispose();
            }
        }

        private static void HandleHeartbeat(BinaryReader reader)
        {
            //  TODO:
            var frameTiming = reader.ReadSingle();
            var blackout = reader.ReadBoolean();

            if (blackout)
                ChangeState(Utils.ServerState.loadingBlackout);
            else if (serverState == Utils.ServerState.loadingBlackout)
                ChangeState(Utils.ServerState.trackingUpdates);

            heartbeatLifetime = 0;
            //throw new NotImplementedException();
        }

        private static void HandleConfig(BinaryReader reader)
        {
            Config.ipd = reader.ReadSingle();
            Config.fov = reader.ReadSingle();
            Config.cubicDistortion = reader.ReadSingle();
            Config.distortion = reader.ReadSingle();
            Config.scale = reader.ReadSingle();
            Config.viewOffset.X = reader.ReadSingle();
            Config.viewOffset.Y = reader.ReadSingle();
            Config.viewOffset.Z = reader.ReadSingle();

            Config.WriteConfig();
            Console.WriteLine("Config file has been updated remotely.");

            SendPacket(CreatePacket(Utils.PacketType.ack));
            //throw new NotImplementedException();
        }

        private static void HandleAck()
        {
            if (serverState == Utils.ServerState.awaitPing)
            {
                Console.WriteLine("response received");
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
