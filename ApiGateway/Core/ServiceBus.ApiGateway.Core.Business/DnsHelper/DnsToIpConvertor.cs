using Microsoft.Extensions.Logging;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.DnsHelper
{
    public class DnsToIpConvertor
    {
        public static string Convert(string value, ILogger logger)
        {
            try
            {
                logger.LogInformation($"dns value{value}");
                var domainPorts = value.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
                var ipPortsStringBuilder = new StringBuilder();
                domainPorts.ForEach(item =>
                {
                    var parts = item.Split(new[] { ":" }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
                    ipPortsStringBuilder.Append($"{MapIp(logger, parts[0])}:{parts[1]},");
                });

                var str = ipPortsStringBuilder.ToString();
                var finalValue = str.Remove(str.Length - 1);
                logger.LogInformation($"dns final value{finalValue}");
                return finalValue;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"error convert dns string to ip. msg :{ex.Message}");
                return value;
            }
        }

        private static string MapIp(ILogger logger, string domain)
        {
            var ip = HostsFileReader.GetIp(domain, logger);

            if (!string.IsNullOrEmpty(ip)) return ip;

            ip = DnsReader.GetIp(domain, logger);

            if (!string.IsNullOrEmpty(ip)) return ip;

            return domain;
        }
    }

}
