using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using TrackingBridge;


//  networking understanding:
//  pcip: xx.xx.xx.67 (specific to the ethernet network)
//  xbip = xx.xx.xx.68 (first three same as pcip, last +1)
//  xbox gateway = pcip
//  subnet = 255.255.255.0  (so that first three must match, but last one can vary)
//  port will just be hardcoded as = 47000.

//  this will make it so that both are in the network with the xbox ip predictably 1 digit off from the host pc

//var remoteIpAddress = Request.HttpContext.Connection.RemoteIpAddress.ToString();

var pcIp = FindEthernet();
if (pcIp == null) {
    Console.WriteLine("No connection was found.\nEnsure the console is directly connected to this PC via ethernet.");
    return;
}
var xbIp = XboxIp(pcIp);

//  TODO:
//  move this all to a first time setup func
Console.WriteLine($"Ethernet connection found!\nSet your Xbox 360 network configuration to match these IP settings:\n");
Console.WriteLine("-------------------------------------------------------");
Console.WriteLine($"    IP Address: {xbIp} \n\n    Subnet Mask: 255.255.255.0 \n\n    Gateway: {pcIp}");
Console.WriteLine("-------------------------------------------------------");
Console.WriteLine("Enter to continue...");
Console.ReadLine();
Console.Clear();

//  server
int port = 47000;
UdpServer.Init(pcIp, port);

static string FindEthernet()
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
            if (address.Address.AddressFamily == AddressFamily.InterNetwork)    //  ipv4
                return address.Address.ToString();
        }
    }

    return null;
}

//  basically just ++ the end of pcip
static string XboxIp(string pcIp)
{
    IPAddress address = IPAddress.Parse(pcIp);
    var bytes = address.GetAddressBytes();

    bytes[3]++;

    return new IPAddress(bytes).ToString();
}