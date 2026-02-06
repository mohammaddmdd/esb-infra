using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class ApiInputOutputTypeCreateModel
    {
        public Guid BankId { get; set; }
        public string Description { get; set; }
        public string Cs { get; set; }
        public byte[] Dll { get; set; }
        public bool IsOutput { get; set; }
        public bool IsActive { get; set; }
        public string ApiOperationId { get; set; }
        public string ApiSoapAction { get; set; }
        public string ApiApiUrl { get; set; }
    }
}
