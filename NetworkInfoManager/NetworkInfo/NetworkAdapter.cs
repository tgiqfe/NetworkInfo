using System.Management;
using System.ServiceProcess;

namespace NetworkInfo.NetworkInfo
{
    public class NetworkAdapter
    {
        /// <summary>
        /// Network address information summary.
        /// </summary>
        public string InterfaceName { get; set; }
        public string DeviceName { get; set; }
        public string DeviceID { get; set; }
        public bool? Enabled { get; set; }
        public string MACAddress { get; set; }
        public NetworkAddressSummary NetworkAddress { get; set; }
        public NetworkAddressSummary ConfiguredNetworkAddress { get; set; }
        public DHCPClientInfo DHCPClient { get; set; }

        private ManagementObject _networkAdapter = null;
        private ManagementObject _networkConfig = null;
        private ManagementObject _pnpEntity = null;
        private ServiceController _deviceService = null;

        public NetworkAdapter(
            ManagementObject netAdapter,
            ManagementObject netConfig,
            ManagementObject pnpEntity,
            ServiceController devService)
        {
            _networkAdapter = netAdapter;
            _networkConfig = netConfig;
            _pnpEntity = pnpEntity;
            _deviceService = devService;

            this.InterfaceName = netAdapter["Name"]?.ToString();
            this.DeviceName = netAdapter["InterfaceDescription"]?.ToString();
            this.DeviceID = netAdapter["DeviceID"]?.ToString();
            this.Enabled = devService == null ?
                null :
                devService.Status == ServiceControllerStatus.Running;
            this.MACAddress = netConfig == null ?
                null :
                netConfig["MACAddress"]?.ToString();
            this.NetworkAddress = NetworkAddressSummary.LoadFromWMI(netAdapter, netConfig);
            this.ConfiguredNetworkAddress = NetworkAddressSummary.LoadFromRegistry(DeviceID);
            this.DHCPClient = NetworkAddress == null && ConfiguredNetworkAddress == null ?
                null :
                new DHCPClientInfo(netConfig, DeviceID);
        }

        public static NetworkAdapter[] Load()
        {
            //  Source data for Network adapter.
            var netAdapters = new ManagementClass(
                    "\\ROOT\\StandardCimv2",
                    "MSFT_NetAdapter",
                    new ObjectGetOptions(null, TimeSpan.MaxValue, true)).
                GetInstances().
                OfType<ManagementObject>();

            //  Source data for Network adapter config.
            var netConfigs = new ManagementClass(
                    "Win32_NetworkAdapterConfiguration").
                GetInstances().
                OfType<ManagementObject>();

            //  Source data for Pnp device.
            var pnpEntities = new ManagementClass(
                    "Win32_PnpEntity").
                GetInstances().
                OfType<ManagementObject>();

            //  Source data for service.
            var devServices = ServiceController.GetDevices();

            return netAdapters.ToList().Select(netAdapter =>
            {
                var netConfig = netConfigs.FirstOrDefault(x => x["SettingID"]?.ToString() == netAdapter["DeviceID"]?.ToString());
                var pnpEntity = pnpEntities.FirstOrDefault(x => x["PNPDeviceID"]?.ToString() == netAdapter["PnPDeviceID"]?.ToString());
                var devService = netConfig == null ?
                    null :
                    devServices.FirstOrDefault(x => x.ServiceName == netConfig["ServiceName"]?.ToString().TrimEnd('.'));
                return new NetworkAdapter(netAdapter, netConfig, pnpEntity, devService);
            }).ToArray();
        }

        public string GetMainIPAddress()
        {
            if (NetworkAddress != null)
            {
                if (NetworkAddress.Addresses?.Length > 0)
                    return NetworkAddress.Addresses[0].IPAddress;
            }
            if (ConfiguredNetworkAddress != null) return ConfiguredNetworkAddress.Addresses[0].IPAddress;
            return null;
        }

        public string GetMainSubnetMask()
        {
            if (NetworkAddress != null)
            {
                if (NetworkAddress.Addresses?.Length > 0)
                    return NetworkAddress.Addresses[0].SubnetMask;
            }
            if (ConfiguredNetworkAddress != null)
            {
                if (ConfiguredNetworkAddress.Addresses?.Length > 0)
                    return ConfiguredNetworkAddress.Addresses[0].SubnetMask;
            }
            return null;
        }

        public string GetMainDefaultGateway()
        {
            if (NetworkAddress != null)
            {
                if (NetworkAddress.DefaultGateway?.Length > 0)
                    return NetworkAddress.DefaultGateway[0];
            }
            if (ConfiguredNetworkAddress != null)
            {
                if (ConfiguredNetworkAddress.DefaultGateway?.Length > 0)
                    return ConfiguredNetworkAddress.DefaultGateway[0];
            }
            return null;
        }

        public string[] GetMainDNSServers()
        {
            if (NetworkAddress != null)
            {
                if (NetworkAddress.DNSServers?.Length > 0)
                    return NetworkAddress?.DNSServers;
            }
            if (ConfiguredNetworkAddress != null)
            {
                if (ConfiguredNetworkAddress.DNSServers?.Length > 0)
                    return ConfiguredNetworkAddress?.DNSServers;
            }
            return null;
        }
    }
}
