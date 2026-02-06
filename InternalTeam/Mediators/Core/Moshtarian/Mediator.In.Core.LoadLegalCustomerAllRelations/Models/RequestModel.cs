using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.LoadLegalCustomerAllRelations.Models
{
    public class RequestModel
    {
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1038")]
        public string CustomerNumber { get; set; }
        public string NationalCode { get; set; }

    }
}
