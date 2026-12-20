using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace CheckSumPro.Services
{
    public sealed record MachineIdentity(string MachineName, string IpAddress, string MacAddress);

    public static class SystemInfoHelper
    {
        public static MachineIdentity GetMachineIdentity()
        {
            string machineName = Environment.MachineName;
            string? ipAddress = null;
            string? macAddress = null;

            try
            {
                var interfaces = NetworkInterface.GetAllNetworkInterfaces()
                    .Where(nic => nic.OperationalStatus == OperationalStatus.Up
                                  && nic.NetworkInterfaceType != NetworkInterfaceType.Loopback
                                  && nic.NetworkInterfaceType != NetworkInterfaceType.Tunnel)
                    .OrderByDescending(nic => nic.GetIPProperties().GatewayAddresses.Count > 0)
                    .ThenByDescending(nic => nic.Speed)
                    .ToList();

                foreach (var nic in interfaces)
                {
                    var ipProps = nic.GetIPProperties();
                    var ipv4 = ipProps.UnicastAddresses
                        .FirstOrDefault(a => a.Address.AddressFamily == AddressFamily.InterNetwork
                                             && !IPAddress.IsLoopback(a.Address));

                    string formattedMac = FormatMac(nic.GetPhysicalAddress());

                    if (ipv4 != null)
                    {
                        ipAddress = ipv4.Address.ToString();
                        if (!string.IsNullOrEmpty(formattedMac))
                        {
                            macAddress = formattedMac;
                            break;
                        }
                    }

                    if (string.IsNullOrEmpty(macAddress) && !string.IsNullOrEmpty(formattedMac))
                    {
                        macAddress = formattedMac;
                    }
                }

                if (string.IsNullOrEmpty(ipAddress))
                {
                    var hostEntry = Dns.GetHostEntry(Dns.GetHostName());
                    ipAddress = hostEntry.AddressList
                        .FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(a))
                        ?.ToString()
                        ?? hostEntry.AddressList.FirstOrDefault(a => !IPAddress.IsLoopback(a))?.ToString();
                }
            }
            catch
            {
                // Fall back to default placeholders below if network info cannot be queried.
            }

            return new MachineIdentity(
                machineName,
                string.IsNullOrWhiteSpace(ipAddress) ? "N/A" : ipAddress,
                string.IsNullOrWhiteSpace(macAddress) ? "N/A" : macAddress);
        }

        private static string FormatMac(PhysicalAddress physicalAddress)
        {
            byte[] bytes = physicalAddress.GetAddressBytes();
            if (bytes.Length == 0 || bytes.All(b => b == 0))
            {
                return string.Empty;
            }
            return string.Join(":", bytes.Select(b => b.ToString("X2")));
        }
    }
}
