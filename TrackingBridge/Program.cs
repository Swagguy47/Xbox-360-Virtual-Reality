using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using TrackingBridge;
using OVRSharp;

//  networking understanding:
//  pcip: xx.xx.xx.67 (specific to the ethernet network)
//  xbip = xx.xx.xx.68 (first three same as pcip, last +1)
//  xbox gateway = pcip
//  subnet = 255.255.255.0  (so that first three must match, but last one can vary)
//  port will just be hardcoded as = 47000.

//  this will make it so that both are in the network with the xbox ip predictably 1 digit off from the host pc

//var remoteIpAddress = Request.HttpContext.Connection.RemoteIpAddress.ToString();
namespace TrackingBridge 
{
    class Program()
    {
        static void Main(string[] args) 
        {
            //  check that a ethernet network exists first
            Utils.pcIp = Utils.FindEthernet(Utils.EthernetRequest.ipv4);
            if (Utils.pcIp == null)
            {
                Console.WriteLine("No connection was found.\nEnsure the console is directly connected to this PC via ethernet and turned on.");
                return;
            }
            Utils.xbIp = Utils.XboxIp(Utils.pcIp);

            Console.WriteLine("Ethernet connection found!");

            Config.ReadConfig();

            VR.InitializeVR();

            //  display ideal 360 ip settings
            UI.ShowIpSettings();
            Console.Clear();

            //  start server
            int port = 47000;
            UdpServer.Init(port);
        }
    }
}