using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class ClientSendSmsModel
    {
        public string MobileNumber { get; set; }
        public string Password { get; set; }
    }
}