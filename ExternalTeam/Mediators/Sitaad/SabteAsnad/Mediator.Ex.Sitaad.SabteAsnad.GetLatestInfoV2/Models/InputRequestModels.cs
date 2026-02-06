using ServiceBus.ApiGateway.Core.Business.Helper;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAsnad.GetLatestInfoV2.Models
{
    public class InputRequest
    {
        public InputCompany TheCCompany { get; set; }
    }

    public class InputCompany
    {
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194;")]
        public string NationalCode { get; set; }

        public string Name { get; set; }
    }
}
