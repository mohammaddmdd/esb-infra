using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class MsgMappingBaseModel
    {
        public string SourceName { get; set; }
        public string SourceRsCode { get; set; }
        public int RsCode { get; set; }
    }

    public class MsgMappingModel: MsgMappingBaseModel
    {
        public string FaMessage { get; set; }
        public string EnMessage { get; set; }
        public string Title { get; set; }
    }

}
