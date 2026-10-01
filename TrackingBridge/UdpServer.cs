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
            //var endpoint = new IPEndPoint(port);
            UdpClient server = new(port);//new(ip, port);

            Console.WriteLine($"listening on: {port}");

            while (true) {
                //send
                IPEndPoint xboxEP = new IPEndPoint(IPAddress.Parse("192.168.50.2"),47000);
                server.Send(new byte[] { 1 }, 1, xboxEP); // reply back

                //  receive
                var remoteEP = new IPEndPoint(IPAddress.Any, 0);
                var data = server.Receive(ref remoteEP); // receiving data
                Console.Write("receive data from " + remoteEP.ToString() + " length: " + data.Length);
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
