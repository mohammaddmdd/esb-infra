using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.InquiryChakadRevokeChequeRequest.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonConverter(typeof(ESBJsonConverter), "Length(:16)")]
        public string SayadId { get; set; }

        public string RequestId { get; set; }
    }
}
