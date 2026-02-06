using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class MediatorUpdateModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Namespace { get; set; }
        public string AttachPath { get; set; }
        public int Zone { get; set; }
        public int RequestTimeout { get; set; }
        public int SkipProviderErrors { get; set; }
        public int Reversible { get; set; }
    }
}
