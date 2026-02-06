using Microsoft.Extensions.Logging;
using System.Net;

namespace ServiceBus.ApiGateway.Core.Business.DnsHelper
{
    public class DnsReader
    {
        public static string GetIp(string domain, ILogger logger)
        {
            var ip = TryStandardDnsResolution(domain, logger);
            if (!string.IsNullOrEmpty(ip))
                return ip;

            return TryAlternativeResolution(domain, logger);
        }

        static string TryStandardDnsResolution(string domain, ILogger logger)
        {
            try
            {
                IPAddress[] addresses = Dns.GetHostAddresses(domain);
                if (addresses == null || addresses.Length == 0)
                    return string.Empty;

                return addresses[0].ToString();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"خطا در روش استاندارد: {ex.Message}");
                return string.Empty;
            }
        }

        static string TryAlternativeResolution(string domain, ILogger logger)
        {
            try
            {
                if (IPAddress.TryParse(domain, out var ipAddress))
                    return ipAddress.ToString();

                if (!domain.StartsWith("www."))
                    return TryStandardDnsResolution($"www.{domain}", logger);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"خطا در روش جایگزین: {ex.Message}");
            }

            return string.Empty;
        }
    }

}
