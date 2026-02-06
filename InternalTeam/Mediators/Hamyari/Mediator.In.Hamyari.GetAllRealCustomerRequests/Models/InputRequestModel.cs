using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Hamyari.GetAllRealCustomerRequests.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string CustomerNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string NationalCode { get; set; }
    }
}
