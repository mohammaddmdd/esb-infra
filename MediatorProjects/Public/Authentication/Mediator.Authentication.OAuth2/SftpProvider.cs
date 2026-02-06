using Microsoft.Extensions.Logging;
using Renci.SshNet;
using ServiceBus.ApiGateway.Core.Business.Options;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;

namespace Mediator.Authentication.OAuth2
{
    public class SftpProvider
    {
        private static object lockObj = new object();

        private void GetOrCreateBasePath(SftpClient sftpClient, string basePath)
        {
            if (!sftpClient.Exists(basePath))
                lock (lockObj)
                {
                    sftpClient.CreateDirectory(basePath);
                }

            sftpClient.ChangeDirectory(basePath);
        }
        private void CreateReqFolder(SftpClient sftpClient, string reqFolder)
        {
            if (!sftpClient.Exists(reqFolder))
                sftpClient.CreateDirectory(reqFolder);

            sftpClient.ChangeDirectory(reqFolder);
        }

        internal void DeleteUploadedFiles(List<FileProperties> files, ILogger logger)
        {
            ServicePointManager.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;

            string ipAddress = SystemSettings.RequestManagerOptions.LargeFileSftpAddress;
            string username = SystemSettings.RequestManagerOptions.LargeFileSftpUsername;
            string password = SystemSettings.RequestManagerOptions.LargeFileSftpPassword;

            using (SftpClient sftpClient = new SftpClient(ipAddress, SystemSettings.RequestManagerOptions.LargeFileSftpPort, username, password))
            {
                sftpClient.Connect();
                try
                {
                    files.ForEach(file =>
                    {
                        try
                        {
                            if (!string.IsNullOrWhiteSpace(file.SftpPath) && sftpClient.Exists(file.SftpPath))
                            {
                                sftpClient.DeleteFile(file.SftpPath);
                                logger.LogInformation($" sftp - uploaded file deleted - name : {file.FileName}");
                            }
                        }
                        catch (Exception ex)
                        {
                            logger.LogError(ex, $"failed to delete uploaded file - sftp- filename : {file.FileName}");
                        }
                    });
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, $"failed to delete uploaded files - sftp- filenames :{string.Join(",", files.Select(file => file.FileName).ToArray())}");
                }
                finally
                {
                    if ((bool)sftpClient?.IsConnected)
                        sftpClient.Disconnect();
                }
            }
        }

        public bool UploadStreamToSftp(Stream stream, string fileName, ILogger logger, string basePath, string reqFolder)
        {
            SftpClient sftpClient = null;
            string fullFileName = "";
            try
            {
                ServicePointManager.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;

                string ipAddress = SystemSettings.RequestManagerOptions.LargeFileSftpAddress;
                string userName = SystemSettings.RequestManagerOptions.LargeFileSftpUsername;
                string password = SystemSettings.RequestManagerOptions.LargeFileSftpPassword;

                sftpClient = new SftpClient(ipAddress, SystemSettings.RequestManagerOptions.LargeFileSftpPort, userName, password);
                sftpClient.Connect();


                GetOrCreateBasePath(sftpClient, basePath);
                CreateReqFolder(sftpClient, reqFolder);

                fullFileName = $"{basePath}/{reqFolder}/{fileName}";

                sftpClient.UploadFile(stream, fullFileName);
                return true;
            }

            catch (Exception ex)
            {
                logger.LogError(ex, "failed to upload data - sftp");
                return false;
            }
            finally
            {
                if (sftpClient.IsConnected)
                    sftpClient.Disconnect();
            }
        }

        internal void DeleteUploadedFiles(string fullFileName, ILogger logger)
        {
            ServicePointManager.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;

            string ipAddress = SystemSettings.RequestManagerOptions.LargeFileSftpAddress;
            string username = SystemSettings.RequestManagerOptions.LargeFileSftpUsername;
            string password = SystemSettings.RequestManagerOptions.LargeFileSftpPassword;


            using (SftpClient sftpClient = new SftpClient(ipAddress, SystemSettings.RequestManagerOptions.LargeFileSftpPort, username, password))
            {
                sftpClient.Connect();
                try
                {
                    if (!string.IsNullOrWhiteSpace(fullFileName) && sftpClient.Exists(fullFileName))
                    {
                        sftpClient.DeleteFile(fullFileName);
                        logger.LogInformation($" sftp - uploaded file deleted - name : {fullFileName}");
                    }
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, $"failed to delete uploaded file - sftp- filename :{fullFileName}");
                }
                finally
                {
                    if ((bool)sftpClient?.IsConnected)
                        sftpClient.Disconnect();
                }
            }
        }

    }
}
