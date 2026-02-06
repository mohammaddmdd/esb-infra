using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class ModuleEndpointGetModel
    {
        public int Id { get; set; }

        public string Url { get; set; }

        public bool HasCertificate { get; set; }

        public ModuleEndpointSSLPolicy SSLPolicy { get; set; }
    }
}
