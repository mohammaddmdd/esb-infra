using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public record ModuleEndpointCertificateModel : BaseRedisInputModel
    {
        public int Id { get; set; }
        public ModuleEndpointSSLPolicy SSLPolicy { get; set; }
        public byte[] Certificate { get; set; }
    }
}