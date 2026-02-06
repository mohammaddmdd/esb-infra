using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Charging.ChargeInfo.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        public string OperatorId { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string OperatorCode { get; set; }
    }
}
