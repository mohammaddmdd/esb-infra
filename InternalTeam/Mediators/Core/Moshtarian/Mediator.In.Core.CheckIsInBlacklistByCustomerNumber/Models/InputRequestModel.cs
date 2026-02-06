using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.CheckIsInBlacklistByCustomerNumber.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1038")]
        public string CustomerNumber { get; set; }
        
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1038")] 
        public string NationalCode { get; set; }
        
        public bool IsReal { get; set; } = true;

    }
}
