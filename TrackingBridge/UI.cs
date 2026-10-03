using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrackingBridge
{
    internal class UI
    {
        public static void Divider(Char character = '-', int count = 40) 
        {
            var line = new string(character,count);
            Console.WriteLine(line);
        }

        public static void AwaitInput() 
        {
            Console.WriteLine("Enter to continue...");
            Console.ReadLine();
        }

        public static void ShowIpSettings() 
        {
            Console.WriteLine($"\nSet your Xbox 360 network configuration to match these IP settings:\n");
            UI.Divider();
            Console.WriteLine($"    IP Address: {Utils.xbIp} \n\n    Subnet Mask: {Utils.FindEthernet(Utils.EthernetRequest.subnetMask)} \n\n    Gateway: {Utils.pcIp}");
            UI.Divider();
            UI.AwaitInput();
        }

        //  TODO
        public static void ShowServerUI() 
        {
            Console.SetCursorPosition(0,0); //  hacky fix for Console.Clear();
            Divider();
            Console.WriteLine("Server:");
            Console.WriteLine($"Using port: {Utils.port}");
            Console.WriteLine($"Server state: {UdpServer.serverState}");
            Console.WriteLine($"Last outgoing packet type: N/A");
            Console.WriteLine($"Last recieved packet type: N/A");
            Divider();
            Console.WriteLine("Devices:");
            Console.WriteLine($"Xbox 360 framerate: N/A");
            Console.WriteLine($"Current headset tracker: N/A");
            Console.WriteLine($"Current left controller: N/A");
            Console.WriteLine($"Current right controller: N/A");
            Divider();
            //  port
            //  360 fps
            //  last recieved packet type
            //  serverstate
            //  last sent packet type
            //  headset device
            //  left controller device
            //  right controller device
        }
    }
}
