using System;
using System.Collections.Generic;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete
{
   public class RequestConnectionInfo : ConnectionInfo
    {
        public static RequestConnectionInfo GetConnectionInfo(ConnectionInfo connectionInfo)
        {
            var requestConnectionInfo = new RequestConnectionInfo();
            requestConnectionInfo.Id = connectionInfo.Id;
            requestConnectionInfo.RemoteIpAddress = connectionInfo.RemoteIpAddress;
            requestConnectionInfo.RemotePort = connectionInfo.RemotePort;
            requestConnectionInfo.LocalIpAddress = connectionInfo.LocalIpAddress;
            requestConnectionInfo.LocalPort = connectionInfo.LocalPort;
            requestConnectionInfo.ClientCertificate = connectionInfo.ClientCertificate;
            return requestConnectionInfo;
        }
        public override Task<X509Certificate2> GetClientCertificateAsync(CancellationToken cancellationToken = new CancellationToken())
        {
            throw new NotImplementedException();
        }

        public override string Id { get; set; }
        public override IPAddress RemoteIpAddress { get; set; }
        public override int RemotePort { get; set; }
        public override IPAddress LocalIpAddress { get; set; }
        public override int LocalPort { get; set; }
        public override X509Certificate2 ClientCertificate { get; set; }
    }
}
