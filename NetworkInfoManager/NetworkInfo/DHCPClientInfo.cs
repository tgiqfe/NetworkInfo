using NetworkInfoManager.Functions;
using System.Management;

namespace NetworkInfo.NetworkInfo
{
    public class DHCPClientInfo
    {
        public bool IpEnabled { get; set; }
        public bool DnsEnabled { get; set; }
        public string DhcpServer { get; set; }

        public DHCPClientInfo(ManagementObject netConfig, string deviceID)
        {
            if (string.IsNullOrEmpty(deviceID)) return;

            string regKeyPath = @$"HKEY_LOCAL_MACHINE\SYSTEM\CurrentControlSet\Services\Tcpip\Parameters\Interfaces\{deviceID}";
            using (var regKey = RegistryHelper.GetRegistryKey(regKeyPath))
            {
                if (regKey != null)
                {
                    if (netConfig == null)
                    {
                        var tempEnDhcpVal = (int)regKey.GetValue("EnableDHCP", 0);
                        this.IpEnabled = tempEnDhcpVal != 0;
                        this.DhcpServer = regKey.GetValue("DhcpServer", "") as string;
                    }
                    else
                    {
                        this.IpEnabled = (bool)netConfig["DHCPEnabled"];
                        this.DhcpServer = netConfig["DHCPServer"]?.ToString();
                    }
                    var tempDnsText = regKey.GetValue("NameServer", "") as string;
                    this.DnsEnabled = this.IpEnabled && string.IsNullOrEmpty(tempDnsText);
                }
            }
        }
    }
}
