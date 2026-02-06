using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class ModuleEndpointUpdateModel
    {
        public string Url { get; set; }
        public ModuleEndpointSSLPolicy SSLPolicy { get; set; }
        public bool IsCertificateDeleted { get; set; }
    }
}
