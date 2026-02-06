using Org.BouncyCastle.Ocsp;
using Quartz.Util;
using ServiceBus.ApiGateway.Dashboard.Feature.Deployment;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Deployment.NCU.AppCmdModels;
using ServiceBus.ORMProvider.DbTypes.Sql;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace ServiceBus.Dashboard.Api.Feature.NodeControlManager.Service;

public class WebserverCommandManager
{
    public async Task<List<Site>> GetSites(CommandLineHandler sshHandler, string siteName = null)
    {
        var resultSites = await sshHandler.RunCommandShell($"C:\\Windows\\System32\\inetsrv\\appcmd list site {(string.IsNullOrWhiteSpace(siteName) ? "" : $"\"{siteName}\"")}");
        var sites = new List<Site>();
        using (var srSite = new StringReader(resultSites.ResultText))
        {
            string line;
            while ((line = srSite.ReadLine()) != null)
            {
                if (line.StartsWith("SITE"))
                    sites.Add(new Site().Convert(line));
            }
        }

        return sites;
    }

    public async Task<List<App>> GetApps(CommandLineHandler sshHandler, string siteName = null)
    {
        var resultApp = await sshHandler.RunCommandShell($"C:\\Windows\\System32\\inetsrv\\appcmd list {(string.IsNullOrWhiteSpace(siteName) ? "app" : $"apps /site.name:\"{siteName}\"")}");
        var apps = new List<App>();
        using (var srApps = new StringReader(resultApp.ResultText))
        {
            string line;
            while ((line = srApps.ReadLine()) != null)
            {
                if (line.StartsWith("APP"))
                    apps.Add(new App().Convert(line));
            }
        }

        return apps;
    }

    public async Task<List<AppPool>> GetAppPools(CommandLineHandler sshHandler, string appPool = null)
    {
        var resultAppPools = await sshHandler.RunCommandShell($"C:\\Windows\\System32\\inetsrv\\appcmd list apppool {(string.IsNullOrWhiteSpace(appPool) ? "" : $"\"{appPool}\"")}");
        var appsPools = new List<AppPool>();
        using (var srApppool = new StringReader(resultAppPools.ResultText))
        {
            string line;
            while ((line = srApppool.ReadLine()) != null)
            {
                if (line.StartsWith("APPPOOL"))
                    appsPools.Add(new AppPool().Convert(line));
            }
        }

        return appsPools;
    }

    public async Task<bool> StopSite(CommandLineHandler sshHandler, string siteName)
    {
        var site = (await GetSites(sshHandler, siteName)).FirstOrDefault();
        if (site != null)
        {
            var stoped = await sshHandler.RunCommandShell($"C:\\Windows\\System32\\inetsrv\\appcmd stop site \"{siteName}\"");
            if (stoped.ResultText.Contains("stopped"))
                return true;
        }
        return false;
    }

    public async Task<bool> StartSite(CommandLineHandler sshHandler, string siteName)
    {
        var site = (await GetSites(sshHandler, siteName)).FirstOrDefault();
        if (site != null)
        {
            var stoped = await sshHandler.RunCommandShell($"C:\\Windows\\System32\\inetsrv\\appcmd start site \"{siteName}\"");
            if (stoped.ResultText.Contains("started"))
                return true;
        }
        return false;
    }

    public async Task<bool> StopAppPool(CommandLineHandler sshHandler, string siteName)
    {
        var site = (await GetSites(sshHandler, siteName)).FirstOrDefault();
        if (site != null)
        {
            var app = (await GetApps(sshHandler, siteName)).FirstOrDefault();
            if (app != null)
            {
                var appPool = (await GetAppPools(sshHandler, siteName)).FirstOrDefault();
                if (appPool != null)
                {
                    var stoped = await sshHandler.RunCommandShell($"C:\\Windows\\System32\\inetsrv\\appcmd stop apppool \"{app.AppPool}\"");
                    if (stoped.ResultText.Contains("stopped"))
                        return true;
                }
            }
        }
        return false;
    }

    public async Task<bool> StartAppPool(CommandLineHandler sshHandler, string siteName)
    {
        var site = (await GetSites(sshHandler, siteName)).FirstOrDefault();
        if (site != null)
        {
            var app = (await GetApps(sshHandler, siteName)).FirstOrDefault();
            if (app != null)
            {
                var appPool = (await GetAppPools(sshHandler, siteName)).FirstOrDefault();
                if (appPool != null)
                {
                    //var stoped = sshHandler.RunCommand($"cd /;cygdrive/c/Windows/System32/inetsrv/appcmd start apppool \"{app.AppPool}\"");
                    var stoped = await sshHandler.RunCommandShell($"C:\\Windows\\System32\\inetsrv\\appcmd start apppool \"{app.AppPool}\"");
                    if (stoped.ResultText.Contains("started"))
                        return true;
                }
            }
        }
        return false;
    }

    public async Task<int> GetProcessingItemsCount(CommandLineHandler sshHandler, string siteName)
    {
        var reqs = await sshHandler.RunCommandShell($"C:\\Windows\\System32\\inetsrv\\appcmd list requests /site.name:\"{siteName}\"");
        using (var lines = new StringReader(reqs.ResultText))
        {
            string line;
            int cnt = 0;
            while ((line = lines.ReadLine()) != null)
            {
                cnt++;
            }

            return cnt;
        }
    }

    public async Task<int> GetWorkerProcessId(CommandLineHandler sshHandler, string siteName)
    {
        var app = (await GetApps(sshHandler, siteName)).FirstOrDefault();
        if (app != null)
        {
            var wp = await sshHandler.RunCommandShell($"C:\\Windows\\System32\\inetsrv\\appcmd list wps /apppool.name:{app.AppPool}");
            using (var lines = new StringReader(wp.ResultText))
            {
                string line;
                int cnt = 0;
                while ((line = lines.ReadLine()) != null)
                {
                    return int.Parse(Regex.Match(line, "\"(.*?)\"").Value.Replace("\"", ""));
                }
            }
        }

        return 0;
    }

    public async Task<string> GetPhysicalPathFromSitename(CommandLineHandler sshHandler, string siteName)
    {
        var site = await sshHandler.RunCommandShell($"C:\\Windows\\System32\\inetsrv\\appcmd list vdir {siteName}/ /text:physicalPath");
        using (var lines = new StringReader(site.ResultText))
        {
            string line;
            int cnt = 0;
            while ((line = lines.ReadLine()) != null)
            {
                return line;
            }
        }
        return "";
    }

    public async Task<bool> CreateBackup(CommandLineHandler sshHandler, string path, string backupPath, string siteName)
    {
        if (string.IsNullOrEmpty(path)) return false;
        //var splitedPath = path.Split(":");
        //string drive = splitedPath[0].ToLower();
        //string linuxPath = splitedPath[1].Replace("\\", "/").TrimStart('/').TrimEnd('/');
        //var remove = sshHandler.RunCommand($"cd /;cd cygdrive/{drive}/;rm -rf BK_{siteName}.zip");
        //var zip = sshHandler.RunCommand($"cd /;cd cygdrive/{drive}/;zip -r {linuxPath}/ BK_{siteName}.zip");
        //var zip2 = sshHandler.RunCommand($"cd /;cd cygdrive/{drive}/;unzip BK_{siteName}.zip .");
        //Compress-Archive -Path C:\Reference -DestinationPath C:\Archives\Draft.zip
        //powershell -Command "Compress-Archive -Path C:\Temp -DestinationPath C:\Temp\..\Draft.zip"
        //D:\Apps\EndVersion\ESB
        //EndVersion.ESB

        var remove = await sshHandler.RunCommandShell($"powershell -Command \"Remove-Item \\\"{backupPath.TrimEnd('\\')}\\BK_{siteName}.zip\\\" -Force\"");
        var archive = await sshHandler.RunCommandShell($"powershell -Command \"Compress-Archive -Path \\\"{path}\\\" -DestinationPath \\\"{backupPath.TrimEnd('\\')}\\BK_{siteName}.zip\\\" \"");

        //var copy = sshHandler.RunCommand($"cd /;cd cygdrive/{drive}/;cp -R {linuxPath} {linuxPath}_BAK");
        //sshHandler.Copy(path, $"{path}/..",$"{siteName}_BK");


        return archive.IsSuccess;
    }

    public async Task<bool> RestoreZipFile(CommandLineHandler sshHandler, string destinationPath, string zipFilePath, string zipFilename)
    {
        if (string.IsNullOrEmpty(destinationPath)) return false;
        if (string.IsNullOrEmpty(zipFilePath)) return false;
        //var splitedPath = path.Split(":");
        //string drive = splitedPath[0].ToLower();
        //string linuxPath = splitedPath[1].Replace("\\", "/").TrimStart('/').TrimEnd('/');
        //var unzip = sshHandler.RunCommand($"cd /;cd cygdrive/{drive}/;unzip BK_{siteName}0.zip");
        //var remove = sshHandler.RunCommand($"cd /;cd cygdrive/{drive}/;rm -rf BK_{siteName}.zip");
        //sshHandler.Copy($"{path}/../{siteName}_BK", $"{path}");

        var aaa = await sshHandler.RunCommandShell($"powershell -Command \"Expand-Archive -Path \\\"{zipFilePath}{zipFilename}\\\" -DestinationPath \\\"{destinationPath}\\\" \"");

        return aaa.IsSuccess;
    }

    public void UploadVersion(CommandLineHandler sshHandler, Stream file, string destinationPath, string filename)
    {
        sshHandler.SendFileToPathStream(file, destinationPath, filename);
    }

    public async Task<bool> ClearPath(CommandLineHandler sshHandler, string path)
    {
        if (string.IsNullOrEmpty(path)) return false;
        //var splitedPath = path.Split(":");
        //string drive = splitedPath[0].ToLower();
        //string linuxPath = splitedPath[1].Replace("\\", "/").TrimStart('/').TrimEnd('/');
        //var remove = sshHandler.RunCommand($"cd /;cd cygdrive/{drive}/;rm -rf {linuxPath}/*");

        var remove = await sshHandler.RunCommandShell($"powershell -Command \"Remove-Item -Path \\\"{path}\\\" -Force -Recurse\"");
        return remove.IsSuccess;
    }

    public async Task<bool> CheckExistPath(CommandLineHandler sshHandler, string path, bool createIfNotExists = false)
    {
        if (string.IsNullOrEmpty(path)) return false;

        var result = await sshHandler.RunCommandShell($"powershell -Command \"Test-Path \\\"{path}\\\" \"");
        bool exists = result.ResultText.ToLower().TrimEnd('\r') == "true";

        if (!exists && createIfNotExists)
        {
            await sshHandler.RunCommandShell($"powershell -Command \"New-Item -ItemType Directory -Path \\\"{path}\\\" \"");
            return await CheckExistPath(sshHandler, path);
        }

        return exists;
    }
}
