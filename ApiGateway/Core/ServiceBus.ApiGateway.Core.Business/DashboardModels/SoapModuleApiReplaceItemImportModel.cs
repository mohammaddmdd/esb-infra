using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class SoapModuleApiReplaceItemImportModel
    {
        public string SoapAction { get; set; }
        public string OperationId { get; set; }
        public int? ModuleApiId { get; set; }
        public string ItemRoute { get; set; }
        public string ReplaceName { get; set; }
        public string ApiUrl { get; set; }
    }
}
