using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Core.AssuranceSearchErp
{
    class RequestModel
    {
        public string CustomerNumber { get; set; }

        public string AssuranceTypeCode { get; set; }
    }
}
