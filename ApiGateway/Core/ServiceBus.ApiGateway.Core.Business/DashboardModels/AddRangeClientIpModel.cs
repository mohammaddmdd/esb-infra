using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class AddRangeClientIpModel
    {
        public int ClientId { get; set; }
        public List<ClientIpModel> IpInfo { get; set; }
    }

}
