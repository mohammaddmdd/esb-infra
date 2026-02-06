using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class SoapModuleApiReplaceItemUpdateModel
    {
        public int Id { get; set; }
        public string ItemRoute { get; set; }
        public string ReplaceName { get; set; }
        public EntityStatus EntityStatus { get; set; }
    }
}
