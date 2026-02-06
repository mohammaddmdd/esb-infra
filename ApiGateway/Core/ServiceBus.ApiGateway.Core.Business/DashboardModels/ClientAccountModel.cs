using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class ClientAccountModel
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string AccountNo { get; set; }
    }
}
