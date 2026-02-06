using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Enums
{
    public enum ModuleEndpointSSLPolicy : byte
    {
        ExactCertificate = 1,
        TrustedCertificate = 2,
        NoCertificate = 3
    };
}