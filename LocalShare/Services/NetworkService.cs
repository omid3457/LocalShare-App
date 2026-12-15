using System;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;

namespace LocalShare.Services
{
    public class NetworkService
    {

        public static IPAddress? GetDeviceIP()
        {
            List<NetworkInterface> Interfaces = [.. NetworkInterface.GetAllNetworkInterfaces().Where(x => x.OperationalStatus == OperationalStatus.Up)];

            foreach (var ni in Interfaces)
            {
                if (ni.NetworkInterfaceType != NetworkInterfaceType.Wireless80211) continue;

                IPInterfaceProperties props;
                try { props = ni.GetIPProperties(); }
                catch (NetworkInformationException) { continue; }

                var addr = props.UnicastAddresses
                    .Select(u => u.Address)
                    .FirstOrDefault(a =>
                        a.AddressFamily == AddressFamily.InterNetwork &&
                        !IPAddress.IsLoopback(a) &&
                        !IsApipa(a));


                if (addr is not null) return addr;
            }
            return null;
        }

        public List<IPAddress> GetAllDeviceIPs()
        {
            List<IPAddress> iPs = [];
            List<NetworkInterface> Interfaces = [.. NetworkInterface.GetAllNetworkInterfaces().Where(x => x.OperationalStatus == OperationalStatus.Up)];

            foreach (var ni in Interfaces)
            {
                if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;

                IPInterfaceProperties props;
                try { props = ni.GetIPProperties(); }
                catch (NetworkInformationException) { continue; }

                var addr = props.UnicastAddresses
                    .Select(u => u.Address)
                    .Where(a =>
                        a.AddressFamily == AddressFamily.InterNetwork &&
                        !IPAddress.IsLoopback(a) &&
                        !IsApipa(a));

                if (addr is not null) iPs.AddRange(addr);
            }
            return iPs;
        }

        public static bool IsNetworkAvailable()
        {
            return NetworkInterface.GetIsNetworkAvailable();
        }

        private static bool IsApipa(IPAddress a)
        {
            var b = a.GetAddressBytes();
            return b[0] == 169 && b[1] == 254;
        }

    }
}
