using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace TrackingBridge
{
    internal class Utils
    {
        public enum EthernetRequest
        {
            ipv4 = 0,
            subnetMask = 1
        };

        public enum DeviceType
        {
            leftController = 0,
            rightController = 1,
            headset = 2
        };

        public enum ServerState
        {
            disconnected = 0,
            awaitPing = 1,
            configHandshake = 2,
            trackingUpdates = 3,
            loadingBlackout = 4 //  ignore lack of heartbeat until new one is received when loading is finished. & reduces 360 packet buildup if tracking data is stopped
        };

        public enum PacketType
        {
            ack = 0,
            heartbeat = 1,
            config = 2,
            vrData = 3
        };

        public struct TrackingPose 
        {
            public Vector3 position;
            public Quaternion rotation;
        }

        public struct Input 
        {
            public float indexTrigger;
            public float handTrigger;
            public Vector2 thumbstick;
            public float startButton;
            public float button1;
            public float button2;
            public float thumbRest;
        }

        public static string pcIp, xbIp;
        public static int port;

        //  returns ipv4 or subnet mask of the pc ethernet adapter 
        public static string FindEthernet(EthernetRequest request = EthernetRequest.ipv4)
        {
            foreach (NetworkInterface adapter in NetworkInterface.GetAllNetworkInterfaces())
            {
                //Console.WriteLine($"{adapter.Name}\n{adapter.Description}");
                if (adapter.OperationalStatus != OperationalStatus.Up)
                    continue;
                if (adapter.NetworkInterfaceType != NetworkInterfaceType.Ethernet)
                    continue;

                foreach (UnicastIPAddressInformation address in adapter.GetIPProperties().UnicastAddresses)
                {
                    if (address.Address.AddressFamily == AddressFamily.InterNetwork && request == EthernetRequest.ipv4)    //  ipv4
                        return address.Address.ToString();
                    if (address.Address.AddressFamily == AddressFamily.InterNetwork && request == EthernetRequest.subnetMask)    //  subnetMask
                        return address.IPv4Mask.ToString();
                }
            }

            return null;
        }

        //  basically just ++ the end of pcip
        public static string XboxIp(string ip)
        {
            IPAddress address = IPAddress.Parse(ip);
            var bytes = address.GetAddressBytes();

            bytes[3]++;

            return new IPAddress(bytes).ToString();
        }
    }
}
