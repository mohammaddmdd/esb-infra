using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace FtpWatcher
{
    public interface IFtpWatcherService
    {
        public Task DoWork();
    }
    public class FtpWatcherService : IFtpWatcherService
    {
        private readonly IOptionsMonitor<Options> optionMonitor;
        private readonly ILogger<Worker> logger;
        private Options Options { get { return optionMonitor.CurrentValue; } }
        public FtpWatcherService(IOptionsMonitor<Options> options, ILogger<Worker> logger)
        {
            this.optionMonitor = options;
            this.logger = logger;
        }

        public async Task DoWork()
        {
            if (Options.Mode != "FtpWatcher")
                return;

            if (Options.AutomationTests != null && Options.AutomationTests.Any())
                foreach (var item in Options.AutomationTests)
                    if (!Directory.Exists(item.AutomationTestSrcAddress))
                        GitCommander.GitInit(item.AutomationTestSrcAddress, item.AutomationTestGitCommand, item.BranchName, logger);


            //For dep
            WatchFtp(Options.SrcAddress, Options.DownloadDirectory);

            //For automationTest
            if (Options.AutomationTests != null && Options.AutomationTests.Any())
                foreach (var item in Options.AutomationTests)
                    if (WatchFtp(item.AutomationTestSrcAddress, item.AutomationTestDownloadDirectory))
                        GitCommander.UpdateGit(item.AutomationTestSrcAddress, item.AutomationTestGitCommand, item.BranchName, logger);
        }

        public bool WatchFtp(string srcAddress, string downloadDirectoryFormat)
        {

            if (!Directory.Exists(srcAddress))
                Directory.CreateDirectory(srcAddress);

            try
            {
                var date = DateTime.Now;
                var downloadDirectory = string.Format(downloadDirectoryFormat, date.ToString("yyyyMMdd"));

                var files = ListFiles(downloadDirectory);
                if (files.Any())
                {
                    var lines = new List<string>();
                    if (File.Exists(srcAddress + "\\History.txt"))
                        lines = File.ReadAllLines(srcAddress + "\\History.txt")
                            .Where(a => a.StartsWith(date.ToString("yyyyMMdd")))
                            .Select(a => a.Replace(date.ToString("yyyyMMdd"), ""))
                            .ToList();

                    var newFiles = files.Where(a => !lines.Any(b => b == a));
                    var downloadedFileAddress = srcAddress + "\\Temp";
                    if (!newFiles.Any())
                        return false;

                    foreach (var item in newFiles)
                    {

                        if (Directory.Exists(downloadedFileAddress))
                            Directory.Delete(downloadedFileAddress, true);

                        Directory.CreateDirectory(downloadedFileAddress);

                        DownloadFileFromFTP(downloadedFileAddress + "\\temp.zip", item, downloadDirectory);
                        UnZipFiles(downloadedFileAddress + "\\temp.zip", srcAddress);

                        if (Directory.Exists(downloadedFileAddress))
                            Directory.Delete(downloadedFileAddress, true);


                        if (File.Exists(srcAddress.Trim('\\') + "\\DeletedFiles.txt"))
                        {
                            var deletedFiles = File.ReadAllLines(srcAddress.Trim('\\') + "\\DeletedFiles.txt");
                            foreach (var deletedFile in deletedFiles)
                                if (File.Exists(deletedFile.Replace("{srcAddress}", srcAddress)))
                                    File.Delete(deletedFile.Replace("{srcAddress}", srcAddress));
                        }

                        if (File.Exists(srcAddress.Trim('\\') + "\\DeletedFiles.txt"))
                            File.Delete(srcAddress.Trim('\\') + "\\DeletedFiles.txt");
                    }

                    File.Delete(srcAddress + "\\History.txt");
                    File.WriteAllLines(srcAddress + "\\History.txt", lines.Union(files).Select(a => date.ToString("yyyyMMdd") + a));

                    return true;
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message + $"downloadDirectoryFormat: {downloadDirectoryFormat}, srcAddress: {srcAddress}");
            }
            return false;
        }


        List<string> ListFiles(string fileDirectory)
        {
            var files = new List<string>();
            try
            {
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(string.Format("ftp://{0}//{1}", Options.FtpAddress, fileDirectory));
                request.Method = WebRequestMethods.Ftp.ListDirectory;
                request.EnableSsl = true;
                request.Credentials = new NetworkCredential(Options.FtpUserName, Options.FtpPassword);
                FtpWebResponse response = (FtpWebResponse)request.GetResponse();
                Stream responseStream = response.GetResponseStream();
                StreamReader reader = new StreamReader(responseStream);
                string names = reader.ReadToEnd();

                reader.Close();
                response.Close();
                request.Abort();
                files = names.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message + $"fileDirectory: {fileDirectory}");
            }
            return files;
        }

        void DownloadFileFromFTP(string outputPath, string fileName, string downloadDirectory)
        {
            string ftpfullpath = "ftp://" + Options.FtpAddress + "//" + downloadDirectory + "//" + fileName;
            int bytesRead = 0;
            byte[] buffer = new byte[2048];

            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpfullpath);
            request.Method = WebRequestMethods.Ftp.DownloadFile;
            request.EnableSsl = true;
            // This example assumes the FTP site uses anonymous logon.
            request.Credentials = new NetworkCredential(Options.FtpUserName, Options.FtpPassword);

            FtpWebResponse response = (FtpWebResponse)request.GetResponse();

            Stream reader = response.GetResponseStream();

            FileStream fileStream = new FileStream(outputPath, FileMode.Create);

            while (true)
            {
                bytesRead = reader.Read(buffer, 0, buffer.Length);

                if (bytesRead == 0)
                    break;

                fileStream.Write(buffer, 0, bytesRead);
            }
            fileStream.Close();

            logger.LogInformation($"Download Complete. Status: {response.StatusDescription}, Url: {ftpfullpath}");
            reader.Close();
            response.Close();
            request.Abort();

        }

        void UnZipFiles(string zipAddress, string srcAddress)
        {
            if (!File.Exists(zipAddress))
                return;

            ZipFile.ExtractToDirectory(zipAddress, srcAddress, true);
        }
    }
}
