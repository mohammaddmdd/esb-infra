using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Infra.Uitlity.Core.Interfaces;
using System;
using System.Linq;
using System.Net;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;

namespace ServiceBus.ApiGateway.Core.Infra.Utility.Concretes
{
    public class ClientIpUtil : IClientIpUtil
    {
        private readonly ILogger _logger;
        private readonly CloudOptions _cloudOptions;

        public ClientIpUtil(ILogger<ClientIpUtil> logger, CloudOptions cloudOptions)
        {
            _logger = logger;
            _cloudOptions = cloudOptions;
        }

        public string GetIp(RequestContext context, string forwardedIpHeader)
        {
            var remoteIp = context.Connection.RemoteIpAddress.ToString();
            try
            {
                if (!IsInCDNs(remoteIp))
                    return remoteIp;

                var forwardedList = forwardedIpHeader?.Split(',', StringSplitOptions.RemoveEmptyEntries);
                if (forwardedList?.Length >= 1)
                    foreach (var item in forwardedList)
                    {
                        var ipAddressesStr = context.Request.Headers[item].FirstOrDefault();

                        if (string.IsNullOrWhiteSpace(ipAddressesStr)) continue;

                        var ipAddressesList = ipAddressesStr.Replace(" ", string.Empty)?.Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();

                        foreach (var ipAddresses in ipAddressesList)
                        {
                            if (!IsInCDNs(ipAddresses))
                            { 
                                remoteIp = ipAddresses;
                                break;
                            }
                            else
                                _logger.LogWarning($"Empty Header {item} From CDN {remoteIp} -- {forwardedIpHeader} .");
                        }
                    }
            }
            catch (System.Exception ex)
            {
                _logger.LogWarning(ex, ex.Message);
            }
            return remoteIp;
        }


        private bool IsInCDNs(string ip)
        {
            try
            {
                return _cloudOptions.Networks.Any(network => IsIpInNetwork(ip, network.Value));
            }
            catch (System.Exception e)
            {
                _logger.LogError(e, e.Message);
                return false;
            }
        }

        private bool IsIpInNetwork(string ipAddress, Network network)
        {
            int CIDRAddressInt = BitConverter.ToInt32(IPAddress.Parse(network.Address).GetAddressBytes(), 0);
            int ipAddressInt = BitConverter.ToInt32(IPAddress.Parse(ipAddress).GetAddressBytes(), 0);
            int CIDR_Mask = IPAddress.HostToNetworkOrder(-1 << (32 - network.Netmask));

            return (ipAddressInt & CIDR_Mask) == (CIDRAddressInt & CIDR_Mask);
        }
    }
}