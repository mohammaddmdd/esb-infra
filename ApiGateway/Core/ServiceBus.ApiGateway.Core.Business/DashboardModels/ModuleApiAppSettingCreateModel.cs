using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class ModuleApiAppSettingCreateModel
    {
        public Guid AppSettingId { get; set; }
        public string OperationId { get; set; }
        public string SoapAction { get; set; }
        public string ApiUrl { get; set; }
    }
}
