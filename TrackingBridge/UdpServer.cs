using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TrackingBridge
{
    internal class UdpServer
    {
        //  https://stackoverflow.com/questions/20038943/simple-udp-example-to-send-and-receive-data-from-same-socket
        public static void Init(string ip, int port) 
        {
            UdpClient server = new(ip, port);

            while (true) {
                var remoteEP = new IPEndPoint(IPAddress.Any, 11000);
                var data = server.Receive(ref remoteEP); // listen on port 11000
                Console.Write("receive data from " + remoteEP.ToString());
                server.Send(new byte[] { 1 }, 1, remoteEP); // reply back
            }
        }

        //  TODO
        static byte[] CreatePacket() {
            var writer = new BinaryWriter(new MemoryStream());
            //writer.Write();
            throw new NotImplementedException();
        }
    }
}
