using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.ExternalRequestHandler.Sftp;
using Renci.SshNet;
using ServiceBus.ApiGateway.Core.Business.Interfaces.SftpRequest;
using ServiceBus.ApiGateway.Core.Business.Options;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Sftp
{
    public class SftpRequestFactory : ISftpRequestFactory
    {
        private readonly ILogger<SftpRequestFactory> _logger;
        private readonly SftpConnectionOptions _sftpConnectionOptions;

        public SftpRequestFactory(ILogger<SftpRequestFactory> logger, SftpConnectionOptions sftpConnectionOptions)
        {
            _logger = logger;
            _sftpConnectionOptions = sftpConnectionOptions;
        }

        public async Task<ConnectionInfo> GetSftpConnection(string host, int port, string username, string publicKeyPath)
        {
            return new ConnectionInfo(host, port, username, await PrivateKeyObject(username, publicKeyPath));
        }

        public async Task<AuthenticationMethod[]> PrivateKeyObject(string username, string publicKeyPath)
        {
            PrivateKeyFile privateKeyFile = new PrivateKeyFile(publicKeyPath);
            PrivateKeyAuthenticationMethod privateKeyAuthenticationMethod =
               new PrivateKeyAuthenticationMethod(username, privateKeyFile);
            return new AuthenticationMethod[]
             {
                 privateKeyAuthenticationMethod
             };
        }

        public SftpClient Create(ISftpRequestModel sftpRequest)
        {
            try
            {
                SftpClient sftpClient;

                var sftpConfig = _sftpConnectionOptions.Connections.Values.FirstOrDefault(f => f.Name.Equals(sftpRequest.ConnectionName, StringComparison.OrdinalIgnoreCase));
                if (sftpConfig != null)
                {
                    var host = string.IsNullOrEmpty(sftpRequest.Host) ? sftpConfig.Host : sftpRequest.Host;
                    var port = sftpRequest.Port == null ? sftpConfig.Port : sftpRequest.Port;
                    var userName = string.IsNullOrEmpty(sftpRequest.UserName) ? sftpConfig.UserName : sftpRequest.UserName;
                    var password = string.IsNullOrEmpty(sftpRequest.Password) ? sftpConfig.Password : sftpRequest.Password;
                    var readWriteTimeout = (double)(sftpRequest.ReadWriteTimeout == null ? _sftpConnectionOptions.ReadWriteTimeout : sftpRequest.ReadWriteTimeout);
                    var connectionLimit = (int)(sftpRequest.ConnectionLimit == null ? _sftpConnectionOptions.ConnectionLimit : sftpRequest.ConnectionLimit);

                    sftpClient = new SftpClient(host, port.GetValueOrDefault(22), userName, password);
                    sftpClient.ConnectionInfo.Timeout = TimeSpan.FromMilliseconds(readWriteTimeout);
                    sftpClient.ConnectionInfo.MaxSessions = connectionLimit;
                    sftpClient.Connect();
                }
                else
                {
                    sftpClient = new SftpClient(sftpRequest.Host, sftpRequest.Port.GetValueOrDefault(22), sftpRequest.UserName, sftpRequest.Password);
                    sftpClient.ConnectionInfo.Timeout = TimeSpan.FromMilliseconds((double)sftpRequest.ReadWriteTimeout);
                    sftpClient.ConnectionInfo.MaxSessions = (int)sftpRequest.ConnectionLimit;
                    sftpClient.Connect();
                }

                return sftpClient;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error SingletonCreateConnection:{sftpRequest.ConnectionName} -- {ex.Message}");
                throw;
            }
        }
    }
}
