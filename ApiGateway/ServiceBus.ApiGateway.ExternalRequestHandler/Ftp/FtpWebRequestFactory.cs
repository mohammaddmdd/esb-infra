using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Interfaces.FtpRequest;
using ServiceBus.ApiGateway.Core.Business.Options;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Ftp
{
    public class FtpWebRequestFactory : IFtpWebRequestFactory
    {
        private readonly ILogger<FtpWebRequestFactory> _logger;
        private readonly FtpConnectionOptions _ftpConnectionOptions;

        public FtpWebRequestFactory(ILogger<FtpWebRequestFactory> logger, FtpConnectionOptions ftpConnectionOptions)
        {
            _logger = logger;
            _ftpConnectionOptions = ftpConnectionOptions;
        }

        public FtpWebRequest Create(IFtpRequestModel ftpRequest, long? contentLength = null)
        {
            try
            {
                FtpWebRequest ftpWebRequest;
                var ftpConfig = _ftpConnectionOptions.Connections.Values.FirstOrDefault(f => f.Name.Equals(ftpRequest.ConnectionName, StringComparison.OrdinalIgnoreCase));

                if (ftpConfig != null)
                {
                    var host = string.IsNullOrEmpty(ftpRequest.Host) ? ftpConfig.Host : ftpRequest.Host;
                    ftpWebRequest = (FtpWebRequest)WebRequest.Create($@"{host.TrimEnd('\\')}/{ftpRequest.Path}");
                    ftpWebRequest.Credentials = new NetworkCredential(string.IsNullOrEmpty(ftpRequest.UserName) ? ftpConfig.UserName : ftpRequest.UserName, string.IsNullOrEmpty(ftpRequest.Password) ? ftpConfig.Password : ftpRequest.Password);
                    ftpWebRequest.KeepAlive = ftpRequest.KeepAlive == null ? _ftpConnectionOptions.KeepAlive : ftpRequest.KeepAlive.GetValueOrDefault(true);
                    ftpWebRequest.ServicePoint.ConnectionLimit = ftpRequest.ConnectionLimit == null ? _ftpConnectionOptions.ConnectionLimit : ftpRequest.ConnectionLimit.GetValueOrDefault(2);
                }
                else
                {
                    ftpWebRequest = (FtpWebRequest)WebRequest.Create($@"{ftpRequest.Host.TrimEnd('\\')}\{ftpRequest.Path}");
                    ftpWebRequest.Credentials = new NetworkCredential(ftpRequest.UserName, ftpRequest.Password);
                    ftpWebRequest.KeepAlive = ftpRequest.KeepAlive.GetValueOrDefault(_ftpConnectionOptions.KeepAlive);
                    ftpWebRequest.ServicePoint.ConnectionLimit = ftpRequest.ConnectionLimit.GetValueOrDefault(_ftpConnectionOptions.ConnectionLimit);
                }

                ftpWebRequest.ReadWriteTimeout = Convert.ToInt32(_ftpConnectionOptions.ReadWriteTimeout);
                ftpWebRequest.UsePassive = _ftpConnectionOptions.UsePassive;
                ftpWebRequest.UseBinary = _ftpConnectionOptions.UseBinary;
                ftpWebRequest.Method = ftpRequest.Method ?? WebRequestMethods.Ftp.UploadFile;
                ftpWebRequest.ContentLength = contentLength ?? (string.IsNullOrWhiteSpace(ftpRequest.Content) ? 0 : ftpRequest.Content.Length);

                return ftpWebRequest;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error SingletonCreateConnection:{ftpRequest.ConnectionName} -- {ex.Message}");
                throw;
            }
        }
    }
}
