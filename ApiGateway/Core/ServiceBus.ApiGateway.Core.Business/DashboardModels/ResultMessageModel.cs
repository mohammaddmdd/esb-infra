using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class ResultMessageInsertOrUpdateModel
    {
        public int RsCode { get; set; }
        public string FaMessage { get; set; }
        public string EnMessage { get; set; }
        public string Title { get; set; }
    }
}
