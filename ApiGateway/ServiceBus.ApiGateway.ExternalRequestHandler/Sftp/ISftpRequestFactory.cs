using Renci.SshNet;
using Renci.SshNet.Sftp;
using ServiceBus.ApiGateway.Core.Business.Interfaces.SftpRequest;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Sftp
{
    public interface ISftpRequestFactory
    {
        SftpClient Create(ISftpRequestModel sftpRequest);
        Task<ConnectionInfo> GetSftpConnection(string host, int port, string username, string publicKeyPath);
        Task<AuthenticationMethod[]> PrivateKeyObject(string username, string publicKeyPath);
    }
}