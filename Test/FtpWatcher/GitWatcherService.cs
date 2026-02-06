using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace FtpWatcher
{
    public interface IGitWatcherService
    {
        public Task DoWork();
    }
    public class GitWatcherService : IGitWatcherService
    {
        private readonly IOptionsMonitor<Options> optionMonitor;
        private readonly ILogger<Worker> logger;
        private Options Options { get { return optionMonitor.CurrentValue; } }
        public GitWatcherService(IOptionsMonitor<Options> options, ILogger<Worker> logger)
        {
            this.optionMonitor = options;
            this.logger = logger;
        }

        public async Task DoWork()
        {
            if (Options.Mode != "GitWatcher")
                return;

            //For dep
            FetchFilesFromRepo(Options.SrcAddress,
                Options.GitCommand,
                Options.SrcAddress + "\\Temp",
                Options.SrcAddress + "\\TempPaths",
                Options.UploadDirectory, "master");

            //For automationTest
            if (Options.AutomationTests != null && Options.AutomationTests.Any())
                foreach (var item in Options.AutomationTests)
                    FetchFilesFromRepo(item.AutomationTestSrcAddress,
                                       item.AutomationTestGitCommand,
                                       item.AutomationTestSrcAddress + "\\Temp",
                                       item.AutomationTestSrcAddress + "\\TempPaths",
                                       item.AutomationTestUploadDirectory,
                                        item.BranchName);

        }

        private void FetchFilesFromRepo(string srcAddress, string gitCommand, string tempAddress, string tempPathsAddress, string uploadDirectory, string branchName)
        {
            try
            {
                if (!Directory.Exists(srcAddress))
                    GitCommander.GitInit(srcAddress, gitCommand, branchName, logger);
                else
                    GitCommander.GitPull(srcAddress, gitCommand, branchName, logger);

                if (!Directory.Exists(tempAddress))
                    Directory.CreateDirectory(tempAddress);
                if (!Directory.Exists(tempPathsAddress))
                    Directory.CreateDirectory(tempPathsAddress);

                var sourceFiles = Directory.EnumerateFiles(srcAddress, "*", SearchOption.AllDirectories).ToList();
                var tempFiles = Directory.EnumerateFiles(tempPathsAddress, "*", SearchOption.AllDirectories).ToList();

                var deletedFiles = tempFiles.Select(a => new FileInfo(a))
                    .Select(a => new
                    {
                        a.FullName,
                        FileInfo = a,
                        CorrectedName = (a.FullName.GetOriginalFileName(a.Extension, logger)).Replace("\\TempPaths", "")
                    })
                    .Where(a =>
                    !a.FullName.Contains("\\Push.cmd") &&
                    !a.FullName.Contains("\\Pull.cmd") &&
                    !a.FullName.Contains("\\uploadingfile.zip") &&
                    !a.FullName.Contains("\\.gitignore") &&
                    !a.CorrectedName.Contains("\\TempPaths") &&
                    !a.CorrectedName.Contains("\\Temp") &&
                    !a.FullName.Contains("\\History.txt") &&
                    !a.FullName.Contains("\\.git\\") &&
                    !a.FullName.Contains("\\.vs\\"))
                    .Where(a => !sourceFiles.Any(b => a.CorrectedName == b)).ToList();

                if (deletedFiles.Count() > 0)
                {
                    if (File.Exists(srcAddress.Trim('\\') + "\\DeletedFiles.txt"))
                        File.Delete(srcAddress.Trim('\\') + "\\DeletedFiles.txt");

                    File.WriteAllLines(srcAddress.Trim('\\') + "\\DeletedFiles.txt", deletedFiles.Select(a => a.CorrectedName.Replace(srcAddress, "{srcAddress}")).Distinct());
                    sourceFiles.Add(srcAddress.Trim('\\') + "\\DeletedFiles.txt");
                }

                var newFiles = sourceFiles.Select(a =>
                    new FileInfo(a)
                ).Where(a =>
                !a.FullName.Contains("\\Push.cmd") &&
                !a.FullName.Contains("\\Pull.cmd") &&
                !a.FullName.Contains("\\uploadingfile.zip") &&
                !a.FullName.Contains("\\.gitignore") &&
                !a.FullName.Contains("\\TempPaths") &&
                !a.FullName.Contains("\\Temp") &&
                !a.FullName.Contains("\\.git\\") &&
                !a.FullName.Contains("\\.vs\\"))
                .Where(a => tempFiles.All(b => IsNewFile(a, b, tempAddress)));

                if (newFiles.Count() == 0)
                    return;

                foreach (var item in newFiles)
                {
                    var directoryName = Path.GetDirectoryName(item.FullName);
                    if (!Directory.Exists(directoryName.Replace(srcAddress, tempPathsAddress)))
                        Directory.CreateDirectory(directoryName.Replace(srcAddress, tempPathsAddress));

                    if (!Directory.Exists(directoryName.Replace(srcAddress, tempAddress)))
                        Directory.CreateDirectory(directoryName.Replace(srcAddress, tempAddress));

                    if (!File.Exists(item.FullName.Replace(srcAddress, tempPathsAddress).ReplaceExtension(item.Extension) + "." + item.LastWriteTime.Ticks + "." + item.Length + item.Extension))
                    {
                        if (!item.FullName.Contains("DeletedFiles"))
                            File.Create(item.FullName.Replace(srcAddress, tempPathsAddress).ReplaceExtension(item.Extension) + "." + item.LastWriteTime.Ticks + "." + item.Length + item.Extension);
                        File.Copy(item.FullName, item.FullName.Replace(srcAddress, tempAddress), true);
                    }
                }

                WriteToFtp(ZipFiles(srcAddress, tempAddress), uploadDirectory);

                if (deletedFiles.Count() > 0)
                {
                    foreach (var item in deletedFiles)
                        if (File.Exists(item.FullName))
                            File.Delete(item.FullName);

                    if (File.Exists(srcAddress.Trim('\\') + "\\DeletedFiles.txt"))
                        File.Delete(srcAddress.Trim('\\') + "\\DeletedFiles.txt");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message);
            }
        }


        bool IsNewFile(FileInfo fileInfo, string tempFile, string tempAddress)
        {
            var res = false;
            try
            {
                res = tempFile.Replace("\\TempPaths", "")
                    != (fileInfo.FullName.ReplaceExtension(fileInfo.Extension) + "." + fileInfo.LastWriteTime.Ticks + "." + fileInfo.Length + fileInfo.Extension);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, ex.Message + $"FileInfoName: {fileInfo.FullName}, FileInfoExtension: {fileInfo.Extension}, tempFile: {tempAddress}");
            }
            return res;
        }

        string ZipFiles(string srcAddress, string tempAddress)
        {
            var zipAddress = srcAddress + "\\uploadingfile.zip";
            if (File.Exists(zipAddress))
                File.Delete(zipAddress);

            ZipFile.CreateFromDirectory(tempAddress, zipAddress, CompressionLevel.Fastest, false);
            Directory.Delete(tempAddress, true);
            return zipAddress;
        }

        void WriteToFtp(string srcFileAddress, string uploadDirectory)
        {

            if (new FileInfo(srcFileAddress).Length > 1000000000)
            {
                logger.LogWarning("Uploading file exceeded 1GByte length");
                return;
            }


            MakeFTPDir(uploadDirectory);
            var fileName = $"{DateTime.Now.TimeOfDay.TotalMilliseconds}.zip";

            var uploadUrl = string.Format("ftp://{0}/{1}/{2}", Options.FtpAddress, uploadDirectory, fileName);
            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(uploadUrl);

            logger.LogInformation(uploadUrl);
            request.Credentials = new NetworkCredential(Options.FtpUserName, Options.FtpPassword);
            request.Proxy = null;
            request.KeepAlive = true;
            request.UseBinary = true;
            request.Method = WebRequestMethods.Ftp.UploadFile;
            request.EnableSsl = true;
            byte[] fileContents = File.ReadAllBytes(srcFileAddress);
            request.ContentLength = fileContents.Length;
            Stream requestStream = request.GetRequestStream();
            requestStream.Write(fileContents, 0, fileContents.Length);
            requestStream.Close();
            FtpWebResponse response = (FtpWebResponse)request.GetResponse();
            logger.LogInformation("File Uploaded. status: {0}, Url: {1}", response.StatusDescription, uploadUrl);
        }

        void MakeFTPDir(string uploadDirectory)
        {
            Stream ftpStream;

            string[] subDirs = uploadDirectory.Split('/');

            string currentDir = string.Format("ftp://{0}", Options.FtpAddress);

            foreach (string subDir in subDirs)
                try
                {
                    currentDir = currentDir + "/" + subDir;
                    var reqFTP = (FtpWebRequest)FtpWebRequest.Create(currentDir);
                    reqFTP.Method = WebRequestMethods.Ftp.MakeDirectory;
                    reqFTP.UseBinary = true;
                    reqFTP.EnableSsl = true;
                    reqFTP.Credentials = new NetworkCredential(Options.FtpUserName, Options.FtpPassword);
                    FtpWebResponse response = (FtpWebResponse)reqFTP.GetResponse();
                    ftpStream = response.GetResponseStream();
                    ftpStream.Close();
                    response.Close();
                }
                catch (Exception) { }
        }
    }
}
