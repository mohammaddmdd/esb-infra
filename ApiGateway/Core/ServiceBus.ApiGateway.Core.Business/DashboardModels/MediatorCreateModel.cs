using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class MediatorCreateModel
    {
        public Guid Guid { get; set; }
        public Guid? EndpointAddressId { get; set; }
        public string Name { get; set; }
        public string Namespace { get; set; }
        public string AttachPath { get; set; }
        public string Zone { get; set; }
        public int RequestTimeout { get; set; }
        public int SkipProviderErrors { get; set; }
        public int Reversible { get; set; }
        public int MediatorType { get; set; }
        public string UsingVersion { get; set; }
    }
}
