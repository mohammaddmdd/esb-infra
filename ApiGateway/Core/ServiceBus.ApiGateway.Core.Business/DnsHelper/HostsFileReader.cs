using Microsoft.Extensions.Logging;

namespace ServiceBus.ApiGateway.Core.Business.DnsHelper
{
    public class HostsFileReader
    {
        private static Dictionary<string, List<string>> _hostsEntries;

        public static string GetIp(string domain, ILogger logger)
        {
            if (_hostsEntries == null)
                ReadHostsFile(logger);

            if (_hostsEntries == null || !_hostsEntries.ContainsKey(domain))
                return string.Empty;

            return _hostsEntries[domain].FirstOrDefault();
        }

        private static void ReadHostsFile(ILogger logger)
        {
            if (_hostsEntries != null) return;
            try
            {
                var hostsPath = GetPath(logger);
                if (string.IsNullOrEmpty(hostsPath)) return;

                _hostsEntries = new Dictionary<string, List<string>>();
                string[] lines = File.ReadAllLines(hostsPath);

                foreach (string line in lines)
                {
                    string cleanedLine = line.Split('#')[0].Trim();
                    if (string.IsNullOrWhiteSpace(cleanedLine))
                        continue;

                    string[] parts = cleanedLine.Split(new[] { ' ', '\t' },
                        StringSplitOptions.RemoveEmptyEntries);

                    if (parts.Length >= 2)
                    {
                        string ip = parts[0];
                        for (int i = 1; i < parts.Length; i++)
                        {
                            string hostname = parts[i].ToLower();

                            if (!_hostsEntries.ContainsKey(hostname))
                            {
                                _hostsEntries[hostname] = new List<string>();
                            }

                            if (!_hostsEntries[hostname].Contains(ip))
                            {
                                _hostsEntries[hostname].Add(ip);
                            }
                        }
                    }
                }
            }

            catch (Exception ex)
            {
                logger.LogError(ex, $"خطا در خواندن فایل hosts: {ex.Message}");
            }

            return;
        }

        private static string GetPath(ILogger logger)
        {
            string windowsHostPath = Path.Combine(GetBasePath(), "drivers", "etc", "hosts");
            if (File.Exists(windowsHostPath)) return windowsHostPath;

            string linuxHostPath = Path.Combine(GetBasePath(), "etc", "hosts");
            if (File.Exists(linuxHostPath)) return linuxHostPath;


            logger.LogError($"فایل پیدا نشد. مسیرهای بررسی. win: {windowsHostPath}, linx: {linuxHostPath}");
            return "";
        }

        private static string GetBasePath(params string[] paths)
        {
            return Environment.GetFolderPath(Environment.SpecialFolder.System);
        }
    }

}
