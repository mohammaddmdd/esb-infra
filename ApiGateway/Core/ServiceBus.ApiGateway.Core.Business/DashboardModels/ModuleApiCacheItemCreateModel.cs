using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class ModuleApiCacheItemCreateModel
    {
        public string InputSelectorString { get; set; }
        public string ApiOperationId { get; set; }
        public string ApiSoapAction { get; set; }
        public string ApiApiUrl { get; set; }
    }
}