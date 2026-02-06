using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Interfaces
{
    public interface IBtmRequest
    {
        string RequestId { get; set; }
        string RequestUrl { get; set; }
        int ClientId { get; set; }
        int RequestTimeOut { get; set; }
    }
}
