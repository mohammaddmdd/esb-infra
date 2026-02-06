using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class SoapItemReplaceModel
    {
        public string ItemRoute { get; set; }
        public string ReplaceName { get; set; }
    }
}
